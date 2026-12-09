using System;
using Epic.OnlineServices.AntiCheatCommon;

namespace Epic.OnlineServices.AntiCheatClient
{
	public sealed class AntiCheatClientInterface : Handle
	{
		public const int AddexternalintegritycatalogApiLatest = 1;

		public const int AddnotifyclientintegrityviolatedApiLatest = 1;

		public const int AddnotifymessagetopeerApiLatest = 1;

		public const int AddnotifymessagetoserverApiLatest = 1;

		public const int AddnotifypeeractionrequiredApiLatest = 1;

		public const int AddnotifypeerauthstatuschangedApiLatest = 1;

		public const int BeginsessionApiLatest = 3;

		public const int EndsessionApiLatest = 1;

		public const int GetprotectmessageoutputlengthApiLatest = 1;

		public const int OnmessagetopeercallbackMaxMessageSize = 512;

		public const int OnmessagetoservercallbackMaxMessageSize = 512;

		public IntPtr PeerSelf = (IntPtr)(-1);

		public const int PollstatusApiLatest = 1;

		public const int ProtectmessageApiLatest = 1;

		public const int ReceivemessagefrompeerApiLatest = 1;

		public const int ReceivemessagefromserverApiLatest = 1;

		public const int RegisterpeerApiLatest = 3;

		public const int RegisterpeerMaxAuthenticationtimeout = 120;

		public const int RegisterpeerMinAuthenticationtimeout = 40;

		public const int Reserved01ApiLatest = 1;

		public const int UnprotectmessageApiLatest = 1;

		public const int UnregisterpeerApiLatest = 1;

		public AntiCheatClientInterface()
		{
		}

		public AntiCheatClientInterface(IntPtr innerHandle)
			: base(innerHandle)
		{
		}

		public Result AddExternalIntegrityCatalog(ref AddExternalIntegrityCatalogOptions options)
		{
			AddExternalIntegrityCatalogOptionsInternal addExternalIntegrityCatalogOptionsInternal = default(AddExternalIntegrityCatalogOptionsInternal);
			addExternalIntegrityCatalogOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_AntiCheatClient_AddExternalIntegrityCatalog(base.InnerHandle, ref addExternalIntegrityCatalogOptionsInternal);
			Helper.Dispose<AddExternalIntegrityCatalogOptionsInternal>(ref addExternalIntegrityCatalogOptionsInternal);
			return result;
		}

		public ulong AddNotifyClientIntegrityViolated(ref AddNotifyClientIntegrityViolatedOptions options, object clientData, OnClientIntegrityViolatedCallback notificationFn)
		{
			AddNotifyClientIntegrityViolatedOptionsInternal addNotifyClientIntegrityViolatedOptionsInternal = default(AddNotifyClientIntegrityViolatedOptionsInternal);
			addNotifyClientIntegrityViolatedOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnClientIntegrityViolatedCallbackInternal onClientIntegrityViolatedCallbackInternal = new OnClientIntegrityViolatedCallbackInternal(AntiCheatClientInterface.OnClientIntegrityViolatedCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, notificationFn, onClientIntegrityViolatedCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_AntiCheatClient_AddNotifyClientIntegrityViolated(base.InnerHandle, ref addNotifyClientIntegrityViolatedOptionsInternal, zero, onClientIntegrityViolatedCallbackInternal);
			Helper.Dispose<AddNotifyClientIntegrityViolatedOptionsInternal>(ref addNotifyClientIntegrityViolatedOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public ulong AddNotifyMessageToPeer(ref AddNotifyMessageToPeerOptions options, object clientData, OnMessageToPeerCallback notificationFn)
		{
			AddNotifyMessageToPeerOptionsInternal addNotifyMessageToPeerOptionsInternal = default(AddNotifyMessageToPeerOptionsInternal);
			addNotifyMessageToPeerOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnMessageToPeerCallbackInternal onMessageToPeerCallbackInternal = new OnMessageToPeerCallbackInternal(AntiCheatClientInterface.OnMessageToPeerCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, notificationFn, onMessageToPeerCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_AntiCheatClient_AddNotifyMessageToPeer(base.InnerHandle, ref addNotifyMessageToPeerOptionsInternal, zero, onMessageToPeerCallbackInternal);
			Helper.Dispose<AddNotifyMessageToPeerOptionsInternal>(ref addNotifyMessageToPeerOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public ulong AddNotifyMessageToServer(ref AddNotifyMessageToServerOptions options, object clientData, OnMessageToServerCallback notificationFn)
		{
			AddNotifyMessageToServerOptionsInternal addNotifyMessageToServerOptionsInternal = default(AddNotifyMessageToServerOptionsInternal);
			addNotifyMessageToServerOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnMessageToServerCallbackInternal onMessageToServerCallbackInternal = new OnMessageToServerCallbackInternal(AntiCheatClientInterface.OnMessageToServerCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, notificationFn, onMessageToServerCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_AntiCheatClient_AddNotifyMessageToServer(base.InnerHandle, ref addNotifyMessageToServerOptionsInternal, zero, onMessageToServerCallbackInternal);
			Helper.Dispose<AddNotifyMessageToServerOptionsInternal>(ref addNotifyMessageToServerOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public ulong AddNotifyPeerActionRequired(ref AddNotifyPeerActionRequiredOptions options, object clientData, OnPeerActionRequiredCallback notificationFn)
		{
			AddNotifyPeerActionRequiredOptionsInternal addNotifyPeerActionRequiredOptionsInternal = default(AddNotifyPeerActionRequiredOptionsInternal);
			addNotifyPeerActionRequiredOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnPeerActionRequiredCallbackInternal onPeerActionRequiredCallbackInternal = new OnPeerActionRequiredCallbackInternal(AntiCheatClientInterface.OnPeerActionRequiredCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, notificationFn, onPeerActionRequiredCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_AntiCheatClient_AddNotifyPeerActionRequired(base.InnerHandle, ref addNotifyPeerActionRequiredOptionsInternal, zero, onPeerActionRequiredCallbackInternal);
			Helper.Dispose<AddNotifyPeerActionRequiredOptionsInternal>(ref addNotifyPeerActionRequiredOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public ulong AddNotifyPeerAuthStatusChanged(ref AddNotifyPeerAuthStatusChangedOptions options, object clientData, OnPeerAuthStatusChangedCallback notificationFn)
		{
			AddNotifyPeerAuthStatusChangedOptionsInternal addNotifyPeerAuthStatusChangedOptionsInternal = default(AddNotifyPeerAuthStatusChangedOptionsInternal);
			addNotifyPeerAuthStatusChangedOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnPeerAuthStatusChangedCallbackInternal onPeerAuthStatusChangedCallbackInternal = new OnPeerAuthStatusChangedCallbackInternal(AntiCheatClientInterface.OnPeerAuthStatusChangedCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, notificationFn, onPeerAuthStatusChangedCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_AntiCheatClient_AddNotifyPeerAuthStatusChanged(base.InnerHandle, ref addNotifyPeerAuthStatusChangedOptionsInternal, zero, onPeerAuthStatusChangedCallbackInternal);
			Helper.Dispose<AddNotifyPeerAuthStatusChangedOptionsInternal>(ref addNotifyPeerAuthStatusChangedOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public Result BeginSession(ref BeginSessionOptions options)
		{
			BeginSessionOptionsInternal beginSessionOptionsInternal = default(BeginSessionOptionsInternal);
			beginSessionOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_AntiCheatClient_BeginSession(base.InnerHandle, ref beginSessionOptionsInternal);
			Helper.Dispose<BeginSessionOptionsInternal>(ref beginSessionOptionsInternal);
			return result;
		}

		public Result EndSession(ref EndSessionOptions options)
		{
			EndSessionOptionsInternal endSessionOptionsInternal = default(EndSessionOptionsInternal);
			endSessionOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_AntiCheatClient_EndSession(base.InnerHandle, ref endSessionOptionsInternal);
			Helper.Dispose<EndSessionOptionsInternal>(ref endSessionOptionsInternal);
			return result;
		}

		public Result GetProtectMessageOutputLength(ref GetProtectMessageOutputLengthOptions options, out uint outBufferSizeBytes)
		{
			GetProtectMessageOutputLengthOptionsInternal getProtectMessageOutputLengthOptionsInternal = default(GetProtectMessageOutputLengthOptionsInternal);
			getProtectMessageOutputLengthOptionsInternal.Set(ref options);
			outBufferSizeBytes = Helper.GetDefault<uint>();
			Result result = Bindings.EOS_AntiCheatClient_GetProtectMessageOutputLength(base.InnerHandle, ref getProtectMessageOutputLengthOptionsInternal, ref outBufferSizeBytes);
			Helper.Dispose<GetProtectMessageOutputLengthOptionsInternal>(ref getProtectMessageOutputLengthOptionsInternal);
			return result;
		}

		public Result PollStatus(ref PollStatusOptions options, out AntiCheatClientViolationType outViolationType, out Utf8String outMessage)
		{
			PollStatusOptionsInternal pollStatusOptionsInternal = default(PollStatusOptionsInternal);
			pollStatusOptionsInternal.Set(ref options);
			outViolationType = Helper.GetDefault<AntiCheatClientViolationType>();
			IntPtr intPtr = Helper.AddAllocation(options.OutMessageLength);
			Result result = Bindings.EOS_AntiCheatClient_PollStatus(base.InnerHandle, ref pollStatusOptionsInternal, ref outViolationType, intPtr);
			Helper.Dispose<PollStatusOptionsInternal>(ref pollStatusOptionsInternal);
			Helper.Get(intPtr, out outMessage);
			Helper.Dispose(ref intPtr);
			return result;
		}

		public Result ProtectMessage(ref ProtectMessageOptions options, ArraySegment<byte> outBuffer, out uint outBytesWritten)
		{
			ProtectMessageOptionsInternal protectMessageOptionsInternal = default(ProtectMessageOptionsInternal);
			protectMessageOptionsInternal.Set(ref options);
			outBytesWritten = 0U;
			IntPtr intPtr = Helper.AddPinnedBuffer(outBuffer);
			Result result = Bindings.EOS_AntiCheatClient_ProtectMessage(base.InnerHandle, ref protectMessageOptionsInternal, intPtr, ref outBytesWritten);
			Helper.Dispose<ProtectMessageOptionsInternal>(ref protectMessageOptionsInternal);
			Helper.Dispose(ref intPtr);
			return result;
		}

		public Result ReceiveMessageFromPeer(ref ReceiveMessageFromPeerOptions options)
		{
			ReceiveMessageFromPeerOptionsInternal receiveMessageFromPeerOptionsInternal = default(ReceiveMessageFromPeerOptionsInternal);
			receiveMessageFromPeerOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_AntiCheatClient_ReceiveMessageFromPeer(base.InnerHandle, ref receiveMessageFromPeerOptionsInternal);
			Helper.Dispose<ReceiveMessageFromPeerOptionsInternal>(ref receiveMessageFromPeerOptionsInternal);
			return result;
		}

		public Result ReceiveMessageFromServer(ref ReceiveMessageFromServerOptions options)
		{
			ReceiveMessageFromServerOptionsInternal receiveMessageFromServerOptionsInternal = default(ReceiveMessageFromServerOptionsInternal);
			receiveMessageFromServerOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_AntiCheatClient_ReceiveMessageFromServer(base.InnerHandle, ref receiveMessageFromServerOptionsInternal);
			Helper.Dispose<ReceiveMessageFromServerOptionsInternal>(ref receiveMessageFromServerOptionsInternal);
			return result;
		}

		public Result RegisterPeer(ref RegisterPeerOptions options)
		{
			RegisterPeerOptionsInternal registerPeerOptionsInternal = default(RegisterPeerOptionsInternal);
			registerPeerOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_AntiCheatClient_RegisterPeer(base.InnerHandle, ref registerPeerOptionsInternal);
			Helper.Dispose<RegisterPeerOptionsInternal>(ref registerPeerOptionsInternal);
			return result;
		}

		public void RemoveNotifyClientIntegrityViolated(ulong notificationId)
		{
			Bindings.EOS_AntiCheatClient_RemoveNotifyClientIntegrityViolated(base.InnerHandle, notificationId);
			Helper.RemoveCallbackByNotificationId(notificationId);
		}

		public void RemoveNotifyMessageToPeer(ulong notificationId)
		{
			Bindings.EOS_AntiCheatClient_RemoveNotifyMessageToPeer(base.InnerHandle, notificationId);
			Helper.RemoveCallbackByNotificationId(notificationId);
		}

		public void RemoveNotifyMessageToServer(ulong notificationId)
		{
			Bindings.EOS_AntiCheatClient_RemoveNotifyMessageToServer(base.InnerHandle, notificationId);
			Helper.RemoveCallbackByNotificationId(notificationId);
		}

		public void RemoveNotifyPeerActionRequired(ulong notificationId)
		{
			Bindings.EOS_AntiCheatClient_RemoveNotifyPeerActionRequired(base.InnerHandle, notificationId);
			Helper.RemoveCallbackByNotificationId(notificationId);
		}

		public void RemoveNotifyPeerAuthStatusChanged(ulong notificationId)
		{
			Bindings.EOS_AntiCheatClient_RemoveNotifyPeerAuthStatusChanged(base.InnerHandle, notificationId);
			Helper.RemoveCallbackByNotificationId(notificationId);
		}

		public Result UnprotectMessage(ref UnprotectMessageOptions options, ArraySegment<byte> outBuffer, out uint outBytesWritten)
		{
			UnprotectMessageOptionsInternal unprotectMessageOptionsInternal = default(UnprotectMessageOptionsInternal);
			unprotectMessageOptionsInternal.Set(ref options);
			outBytesWritten = 0U;
			IntPtr intPtr = Helper.AddPinnedBuffer(outBuffer);
			Result result = Bindings.EOS_AntiCheatClient_UnprotectMessage(base.InnerHandle, ref unprotectMessageOptionsInternal, intPtr, ref outBytesWritten);
			Helper.Dispose<UnprotectMessageOptionsInternal>(ref unprotectMessageOptionsInternal);
			Helper.Dispose(ref intPtr);
			return result;
		}

		public Result UnregisterPeer(ref UnregisterPeerOptions options)
		{
			UnregisterPeerOptionsInternal unregisterPeerOptionsInternal = default(UnregisterPeerOptionsInternal);
			unregisterPeerOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_AntiCheatClient_UnregisterPeer(base.InnerHandle, ref unregisterPeerOptionsInternal);
			Helper.Dispose<UnregisterPeerOptionsInternal>(ref unregisterPeerOptionsInternal);
			return result;
		}

		[MonoPInvokeCallback(typeof(OnClientIntegrityViolatedCallbackInternal))]
		internal static void OnClientIntegrityViolatedCallbackInternalImplementation(ref OnClientIntegrityViolatedCallbackInfoInternal data)
		{
			OnClientIntegrityViolatedCallback onClientIntegrityViolatedCallback;
			OnClientIntegrityViolatedCallbackInfo onClientIntegrityViolatedCallbackInfo;
			if (Helper.TryGetCallback<OnClientIntegrityViolatedCallbackInfoInternal, OnClientIntegrityViolatedCallback, OnClientIntegrityViolatedCallbackInfo>(ref data, out onClientIntegrityViolatedCallback, out onClientIntegrityViolatedCallbackInfo))
			{
				onClientIntegrityViolatedCallback(ref onClientIntegrityViolatedCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnMessageToPeerCallbackInternal))]
		internal static void OnMessageToPeerCallbackInternalImplementation(ref OnMessageToClientCallbackInfoInternal data)
		{
			OnMessageToPeerCallback onMessageToPeerCallback;
			OnMessageToClientCallbackInfo onMessageToClientCallbackInfo;
			if (Helper.TryGetCallback<OnMessageToClientCallbackInfoInternal, OnMessageToPeerCallback, OnMessageToClientCallbackInfo>(ref data, out onMessageToPeerCallback, out onMessageToClientCallbackInfo))
			{
				onMessageToPeerCallback(ref onMessageToClientCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnMessageToServerCallbackInternal))]
		internal static void OnMessageToServerCallbackInternalImplementation(ref OnMessageToServerCallbackInfoInternal data)
		{
			OnMessageToServerCallback onMessageToServerCallback;
			OnMessageToServerCallbackInfo onMessageToServerCallbackInfo;
			if (Helper.TryGetCallback<OnMessageToServerCallbackInfoInternal, OnMessageToServerCallback, OnMessageToServerCallbackInfo>(ref data, out onMessageToServerCallback, out onMessageToServerCallbackInfo))
			{
				onMessageToServerCallback(ref onMessageToServerCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnPeerActionRequiredCallbackInternal))]
		internal static void OnPeerActionRequiredCallbackInternalImplementation(ref OnClientActionRequiredCallbackInfoInternal data)
		{
			OnPeerActionRequiredCallback onPeerActionRequiredCallback;
			OnClientActionRequiredCallbackInfo onClientActionRequiredCallbackInfo;
			if (Helper.TryGetCallback<OnClientActionRequiredCallbackInfoInternal, OnPeerActionRequiredCallback, OnClientActionRequiredCallbackInfo>(ref data, out onPeerActionRequiredCallback, out onClientActionRequiredCallbackInfo))
			{
				onPeerActionRequiredCallback(ref onClientActionRequiredCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnPeerAuthStatusChangedCallbackInternal))]
		internal static void OnPeerAuthStatusChangedCallbackInternalImplementation(ref OnClientAuthStatusChangedCallbackInfoInternal data)
		{
			OnPeerAuthStatusChangedCallback onPeerAuthStatusChangedCallback;
			OnClientAuthStatusChangedCallbackInfo onClientAuthStatusChangedCallbackInfo;
			if (Helper.TryGetCallback<OnClientAuthStatusChangedCallbackInfoInternal, OnPeerAuthStatusChangedCallback, OnClientAuthStatusChangedCallbackInfo>(ref data, out onPeerAuthStatusChangedCallback, out onClientAuthStatusChangedCallbackInfo))
			{
				onPeerAuthStatusChangedCallback(ref onClientAuthStatusChangedCallbackInfo);
			}
		}
	}
}
