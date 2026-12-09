using System;

namespace Epic.OnlineServices.P2P
{
	public sealed class P2PInterface : Handle
	{
		public const int AcceptconnectionApiLatest = 1;

		public const int AddnotifyincomingpacketqueuefullApiLatest = 1;

		public const int AddnotifypeerconnectionclosedApiLatest = 1;

		public const int AddnotifypeerconnectionestablishedApiLatest = 1;

		public const int AddnotifypeerconnectioninterruptedApiLatest = 1;

		public const int AddnotifypeerconnectionrequestApiLatest = 1;

		public const int ClearpacketqueueApiLatest = 1;

		public const int CloseconnectionApiLatest = 1;

		public const int CloseconnectionsApiLatest = 1;

		public const int GetnattypeApiLatest = 1;

		public const int GetnextreceivedpacketsizeApiLatest = 2;

		public const int GetpacketqueueinfoApiLatest = 1;

		public const int GetportrangeApiLatest = 1;

		public const int GetrelaycontrolApiLatest = 1;

		public const int MaxConnections = 32;

		public const int MaxPacketSize = 1170;

		public const int MaxQueueSizeUnlimited = 0;

		public const int QuerynattypeApiLatest = 1;

		public const int ReceivepacketApiLatest = 2;

		public const int SendpacketApiLatest = 3;

		public const int SetpacketqueuesizeApiLatest = 1;

		public const int SetportrangeApiLatest = 1;

		public const int SetrelaycontrolApiLatest = 1;

		public const int SocketidApiLatest = 1;

		public const int SocketidSocketnameSize = 33;

		public P2PInterface()
		{
		}

		public P2PInterface(IntPtr innerHandle)
			: base(innerHandle)
		{
		}

		public Result AcceptConnection(ref AcceptConnectionOptions options)
		{
			AcceptConnectionOptionsInternal acceptConnectionOptionsInternal = default(AcceptConnectionOptionsInternal);
			acceptConnectionOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_P2P_AcceptConnection(base.InnerHandle, ref acceptConnectionOptionsInternal);
			Helper.Dispose<AcceptConnectionOptionsInternal>(ref acceptConnectionOptionsInternal);
			return result;
		}

		public ulong AddNotifyIncomingPacketQueueFull(ref AddNotifyIncomingPacketQueueFullOptions options, object clientData, OnIncomingPacketQueueFullCallback incomingPacketQueueFullHandler)
		{
			AddNotifyIncomingPacketQueueFullOptionsInternal addNotifyIncomingPacketQueueFullOptionsInternal = default(AddNotifyIncomingPacketQueueFullOptionsInternal);
			addNotifyIncomingPacketQueueFullOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnIncomingPacketQueueFullCallbackInternal onIncomingPacketQueueFullCallbackInternal = new OnIncomingPacketQueueFullCallbackInternal(P2PInterface.OnIncomingPacketQueueFullCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, incomingPacketQueueFullHandler, onIncomingPacketQueueFullCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_P2P_AddNotifyIncomingPacketQueueFull(base.InnerHandle, ref addNotifyIncomingPacketQueueFullOptionsInternal, zero, onIncomingPacketQueueFullCallbackInternal);
			Helper.Dispose<AddNotifyIncomingPacketQueueFullOptionsInternal>(ref addNotifyIncomingPacketQueueFullOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public ulong AddNotifyPeerConnectionClosed(ref AddNotifyPeerConnectionClosedOptions options, object clientData, OnRemoteConnectionClosedCallback connectionClosedHandler)
		{
			AddNotifyPeerConnectionClosedOptionsInternal addNotifyPeerConnectionClosedOptionsInternal = default(AddNotifyPeerConnectionClosedOptionsInternal);
			addNotifyPeerConnectionClosedOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnRemoteConnectionClosedCallbackInternal onRemoteConnectionClosedCallbackInternal = new OnRemoteConnectionClosedCallbackInternal(P2PInterface.OnRemoteConnectionClosedCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, connectionClosedHandler, onRemoteConnectionClosedCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_P2P_AddNotifyPeerConnectionClosed(base.InnerHandle, ref addNotifyPeerConnectionClosedOptionsInternal, zero, onRemoteConnectionClosedCallbackInternal);
			Helper.Dispose<AddNotifyPeerConnectionClosedOptionsInternal>(ref addNotifyPeerConnectionClosedOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public ulong AddNotifyPeerConnectionEstablished(ref AddNotifyPeerConnectionEstablishedOptions options, object clientData, OnPeerConnectionEstablishedCallback connectionEstablishedHandler)
		{
			AddNotifyPeerConnectionEstablishedOptionsInternal addNotifyPeerConnectionEstablishedOptionsInternal = default(AddNotifyPeerConnectionEstablishedOptionsInternal);
			addNotifyPeerConnectionEstablishedOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnPeerConnectionEstablishedCallbackInternal onPeerConnectionEstablishedCallbackInternal = new OnPeerConnectionEstablishedCallbackInternal(P2PInterface.OnPeerConnectionEstablishedCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, connectionEstablishedHandler, onPeerConnectionEstablishedCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_P2P_AddNotifyPeerConnectionEstablished(base.InnerHandle, ref addNotifyPeerConnectionEstablishedOptionsInternal, zero, onPeerConnectionEstablishedCallbackInternal);
			Helper.Dispose<AddNotifyPeerConnectionEstablishedOptionsInternal>(ref addNotifyPeerConnectionEstablishedOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public ulong AddNotifyPeerConnectionInterrupted(ref AddNotifyPeerConnectionInterruptedOptions options, object clientData, OnPeerConnectionInterruptedCallback connectionInterruptedHandler)
		{
			AddNotifyPeerConnectionInterruptedOptionsInternal addNotifyPeerConnectionInterruptedOptionsInternal = default(AddNotifyPeerConnectionInterruptedOptionsInternal);
			addNotifyPeerConnectionInterruptedOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnPeerConnectionInterruptedCallbackInternal onPeerConnectionInterruptedCallbackInternal = new OnPeerConnectionInterruptedCallbackInternal(P2PInterface.OnPeerConnectionInterruptedCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, connectionInterruptedHandler, onPeerConnectionInterruptedCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_P2P_AddNotifyPeerConnectionInterrupted(base.InnerHandle, ref addNotifyPeerConnectionInterruptedOptionsInternal, zero, onPeerConnectionInterruptedCallbackInternal);
			Helper.Dispose<AddNotifyPeerConnectionInterruptedOptionsInternal>(ref addNotifyPeerConnectionInterruptedOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public ulong AddNotifyPeerConnectionRequest(ref AddNotifyPeerConnectionRequestOptions options, object clientData, OnIncomingConnectionRequestCallback connectionRequestHandler)
		{
			AddNotifyPeerConnectionRequestOptionsInternal addNotifyPeerConnectionRequestOptionsInternal = default(AddNotifyPeerConnectionRequestOptionsInternal);
			addNotifyPeerConnectionRequestOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnIncomingConnectionRequestCallbackInternal onIncomingConnectionRequestCallbackInternal = new OnIncomingConnectionRequestCallbackInternal(P2PInterface.OnIncomingConnectionRequestCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, connectionRequestHandler, onIncomingConnectionRequestCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_P2P_AddNotifyPeerConnectionRequest(base.InnerHandle, ref addNotifyPeerConnectionRequestOptionsInternal, zero, onIncomingConnectionRequestCallbackInternal);
			Helper.Dispose<AddNotifyPeerConnectionRequestOptionsInternal>(ref addNotifyPeerConnectionRequestOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public Result ClearPacketQueue(ref ClearPacketQueueOptions options)
		{
			ClearPacketQueueOptionsInternal clearPacketQueueOptionsInternal = default(ClearPacketQueueOptionsInternal);
			clearPacketQueueOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_P2P_ClearPacketQueue(base.InnerHandle, ref clearPacketQueueOptionsInternal);
			Helper.Dispose<ClearPacketQueueOptionsInternal>(ref clearPacketQueueOptionsInternal);
			return result;
		}

		public Result CloseConnection(ref CloseConnectionOptions options)
		{
			CloseConnectionOptionsInternal closeConnectionOptionsInternal = default(CloseConnectionOptionsInternal);
			closeConnectionOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_P2P_CloseConnection(base.InnerHandle, ref closeConnectionOptionsInternal);
			Helper.Dispose<CloseConnectionOptionsInternal>(ref closeConnectionOptionsInternal);
			return result;
		}

		public Result CloseConnections(ref CloseConnectionsOptions options)
		{
			CloseConnectionsOptionsInternal closeConnectionsOptionsInternal = default(CloseConnectionsOptionsInternal);
			closeConnectionsOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_P2P_CloseConnections(base.InnerHandle, ref closeConnectionsOptionsInternal);
			Helper.Dispose<CloseConnectionsOptionsInternal>(ref closeConnectionsOptionsInternal);
			return result;
		}

		public Result GetNATType(ref GetNATTypeOptions options, out NATType outNATType)
		{
			GetNATTypeOptionsInternal getNATTypeOptionsInternal = default(GetNATTypeOptionsInternal);
			getNATTypeOptionsInternal.Set(ref options);
			outNATType = Helper.GetDefault<NATType>();
			Result result = Bindings.EOS_P2P_GetNATType(base.InnerHandle, ref getNATTypeOptionsInternal, ref outNATType);
			Helper.Dispose<GetNATTypeOptionsInternal>(ref getNATTypeOptionsInternal);
			return result;
		}

		public Result GetNextReceivedPacketSize(ref GetNextReceivedPacketSizeOptions options, out uint outPacketSizeBytes)
		{
			GetNextReceivedPacketSizeOptionsInternal getNextReceivedPacketSizeOptionsInternal = default(GetNextReceivedPacketSizeOptionsInternal);
			getNextReceivedPacketSizeOptionsInternal.Set(ref options);
			outPacketSizeBytes = Helper.GetDefault<uint>();
			Result result = Bindings.EOS_P2P_GetNextReceivedPacketSize(base.InnerHandle, ref getNextReceivedPacketSizeOptionsInternal, ref outPacketSizeBytes);
			Helper.Dispose<GetNextReceivedPacketSizeOptionsInternal>(ref getNextReceivedPacketSizeOptionsInternal);
			return result;
		}

		public Result GetPacketQueueInfo(ref GetPacketQueueInfoOptions options, out PacketQueueInfo outPacketQueueInfo)
		{
			GetPacketQueueInfoOptionsInternal getPacketQueueInfoOptionsInternal = default(GetPacketQueueInfoOptionsInternal);
			getPacketQueueInfoOptionsInternal.Set(ref options);
			PacketQueueInfoInternal @default = Helper.GetDefault<PacketQueueInfoInternal>();
			Result result = Bindings.EOS_P2P_GetPacketQueueInfo(base.InnerHandle, ref getPacketQueueInfoOptionsInternal, ref @default);
			Helper.Dispose<GetPacketQueueInfoOptionsInternal>(ref getPacketQueueInfoOptionsInternal);
			Helper.Get<PacketQueueInfoInternal, PacketQueueInfo>(ref @default, out outPacketQueueInfo);
			return result;
		}

		public Result GetPortRange(ref GetPortRangeOptions options, out ushort outPort, out ushort outNumAdditionalPortsToTry)
		{
			GetPortRangeOptionsInternal getPortRangeOptionsInternal = default(GetPortRangeOptionsInternal);
			getPortRangeOptionsInternal.Set(ref options);
			outPort = Helper.GetDefault<ushort>();
			outNumAdditionalPortsToTry = Helper.GetDefault<ushort>();
			Result result = Bindings.EOS_P2P_GetPortRange(base.InnerHandle, ref getPortRangeOptionsInternal, ref outPort, ref outNumAdditionalPortsToTry);
			Helper.Dispose<GetPortRangeOptionsInternal>(ref getPortRangeOptionsInternal);
			return result;
		}

		public Result GetRelayControl(ref GetRelayControlOptions options, out RelayControl outRelayControl)
		{
			GetRelayControlOptionsInternal getRelayControlOptionsInternal = default(GetRelayControlOptionsInternal);
			getRelayControlOptionsInternal.Set(ref options);
			outRelayControl = Helper.GetDefault<RelayControl>();
			Result result = Bindings.EOS_P2P_GetRelayControl(base.InnerHandle, ref getRelayControlOptionsInternal, ref outRelayControl);
			Helper.Dispose<GetRelayControlOptionsInternal>(ref getRelayControlOptionsInternal);
			return result;
		}

		public void QueryNATType(ref QueryNATTypeOptions options, object clientData, OnQueryNATTypeCompleteCallback completionDelegate)
		{
			QueryNATTypeOptionsInternal queryNATTypeOptionsInternal = default(QueryNATTypeOptionsInternal);
			queryNATTypeOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnQueryNATTypeCompleteCallbackInternal onQueryNATTypeCompleteCallbackInternal = new OnQueryNATTypeCompleteCallbackInternal(P2PInterface.OnQueryNATTypeCompleteCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onQueryNATTypeCompleteCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_P2P_QueryNATType(base.InnerHandle, ref queryNATTypeOptionsInternal, zero, onQueryNATTypeCompleteCallbackInternal);
			Helper.Dispose<QueryNATTypeOptionsInternal>(ref queryNATTypeOptionsInternal);
		}

		public void RemoveNotifyIncomingPacketQueueFull(ulong notificationId)
		{
			Bindings.EOS_P2P_RemoveNotifyIncomingPacketQueueFull(base.InnerHandle, notificationId);
			Helper.RemoveCallbackByNotificationId(notificationId);
		}

		public void RemoveNotifyPeerConnectionClosed(ulong notificationId)
		{
			Bindings.EOS_P2P_RemoveNotifyPeerConnectionClosed(base.InnerHandle, notificationId);
			Helper.RemoveCallbackByNotificationId(notificationId);
		}

		public void RemoveNotifyPeerConnectionEstablished(ulong notificationId)
		{
			Bindings.EOS_P2P_RemoveNotifyPeerConnectionEstablished(base.InnerHandle, notificationId);
			Helper.RemoveCallbackByNotificationId(notificationId);
		}

		public void RemoveNotifyPeerConnectionInterrupted(ulong notificationId)
		{
			Bindings.EOS_P2P_RemoveNotifyPeerConnectionInterrupted(base.InnerHandle, notificationId);
			Helper.RemoveCallbackByNotificationId(notificationId);
		}

		public void RemoveNotifyPeerConnectionRequest(ulong notificationId)
		{
			Bindings.EOS_P2P_RemoveNotifyPeerConnectionRequest(base.InnerHandle, notificationId);
			Helper.RemoveCallbackByNotificationId(notificationId);
		}

		public Result SendPacket(ref SendPacketOptions options)
		{
			SendPacketOptionsInternal sendPacketOptionsInternal = default(SendPacketOptionsInternal);
			sendPacketOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_P2P_SendPacket(base.InnerHandle, ref sendPacketOptionsInternal);
			Helper.Dispose<SendPacketOptionsInternal>(ref sendPacketOptionsInternal);
			return result;
		}

		public Result SetPacketQueueSize(ref SetPacketQueueSizeOptions options)
		{
			SetPacketQueueSizeOptionsInternal setPacketQueueSizeOptionsInternal = default(SetPacketQueueSizeOptionsInternal);
			setPacketQueueSizeOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_P2P_SetPacketQueueSize(base.InnerHandle, ref setPacketQueueSizeOptionsInternal);
			Helper.Dispose<SetPacketQueueSizeOptionsInternal>(ref setPacketQueueSizeOptionsInternal);
			return result;
		}

		public Result SetPortRange(ref SetPortRangeOptions options)
		{
			SetPortRangeOptionsInternal setPortRangeOptionsInternal = default(SetPortRangeOptionsInternal);
			setPortRangeOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_P2P_SetPortRange(base.InnerHandle, ref setPortRangeOptionsInternal);
			Helper.Dispose<SetPortRangeOptionsInternal>(ref setPortRangeOptionsInternal);
			return result;
		}

		public Result SetRelayControl(ref SetRelayControlOptions options)
		{
			SetRelayControlOptionsInternal setRelayControlOptionsInternal = default(SetRelayControlOptionsInternal);
			setRelayControlOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_P2P_SetRelayControl(base.InnerHandle, ref setRelayControlOptionsInternal);
			Helper.Dispose<SetRelayControlOptionsInternal>(ref setRelayControlOptionsInternal);
			return result;
		}

		[MonoPInvokeCallback(typeof(OnIncomingConnectionRequestCallbackInternal))]
		internal static void OnIncomingConnectionRequestCallbackInternalImplementation(ref OnIncomingConnectionRequestInfoInternal data)
		{
			OnIncomingConnectionRequestCallback onIncomingConnectionRequestCallback;
			OnIncomingConnectionRequestInfo onIncomingConnectionRequestInfo;
			if (Helper.TryGetCallback<OnIncomingConnectionRequestInfoInternal, OnIncomingConnectionRequestCallback, OnIncomingConnectionRequestInfo>(ref data, out onIncomingConnectionRequestCallback, out onIncomingConnectionRequestInfo))
			{
				onIncomingConnectionRequestCallback(ref onIncomingConnectionRequestInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnIncomingPacketQueueFullCallbackInternal))]
		internal static void OnIncomingPacketQueueFullCallbackInternalImplementation(ref OnIncomingPacketQueueFullInfoInternal data)
		{
			OnIncomingPacketQueueFullCallback onIncomingPacketQueueFullCallback;
			OnIncomingPacketQueueFullInfo onIncomingPacketQueueFullInfo;
			if (Helper.TryGetCallback<OnIncomingPacketQueueFullInfoInternal, OnIncomingPacketQueueFullCallback, OnIncomingPacketQueueFullInfo>(ref data, out onIncomingPacketQueueFullCallback, out onIncomingPacketQueueFullInfo))
			{
				onIncomingPacketQueueFullCallback(ref onIncomingPacketQueueFullInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnPeerConnectionEstablishedCallbackInternal))]
		internal static void OnPeerConnectionEstablishedCallbackInternalImplementation(ref OnPeerConnectionEstablishedInfoInternal data)
		{
			OnPeerConnectionEstablishedCallback onPeerConnectionEstablishedCallback;
			OnPeerConnectionEstablishedInfo onPeerConnectionEstablishedInfo;
			if (Helper.TryGetCallback<OnPeerConnectionEstablishedInfoInternal, OnPeerConnectionEstablishedCallback, OnPeerConnectionEstablishedInfo>(ref data, out onPeerConnectionEstablishedCallback, out onPeerConnectionEstablishedInfo))
			{
				onPeerConnectionEstablishedCallback(ref onPeerConnectionEstablishedInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnPeerConnectionInterruptedCallbackInternal))]
		internal static void OnPeerConnectionInterruptedCallbackInternalImplementation(ref OnPeerConnectionInterruptedInfoInternal data)
		{
			OnPeerConnectionInterruptedCallback onPeerConnectionInterruptedCallback;
			OnPeerConnectionInterruptedInfo onPeerConnectionInterruptedInfo;
			if (Helper.TryGetCallback<OnPeerConnectionInterruptedInfoInternal, OnPeerConnectionInterruptedCallback, OnPeerConnectionInterruptedInfo>(ref data, out onPeerConnectionInterruptedCallback, out onPeerConnectionInterruptedInfo))
			{
				onPeerConnectionInterruptedCallback(ref onPeerConnectionInterruptedInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnQueryNATTypeCompleteCallbackInternal))]
		internal static void OnQueryNATTypeCompleteCallbackInternalImplementation(ref OnQueryNATTypeCompleteInfoInternal data)
		{
			OnQueryNATTypeCompleteCallback onQueryNATTypeCompleteCallback;
			OnQueryNATTypeCompleteInfo onQueryNATTypeCompleteInfo;
			if (Helper.TryGetAndRemoveCallback<OnQueryNATTypeCompleteInfoInternal, OnQueryNATTypeCompleteCallback, OnQueryNATTypeCompleteInfo>(ref data, out onQueryNATTypeCompleteCallback, out onQueryNATTypeCompleteInfo))
			{
				onQueryNATTypeCompleteCallback(ref onQueryNATTypeCompleteInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnRemoteConnectionClosedCallbackInternal))]
		internal static void OnRemoteConnectionClosedCallbackInternalImplementation(ref OnRemoteConnectionClosedInfoInternal data)
		{
			OnRemoteConnectionClosedCallback onRemoteConnectionClosedCallback;
			OnRemoteConnectionClosedInfo onRemoteConnectionClosedInfo;
			if (Helper.TryGetCallback<OnRemoteConnectionClosedInfoInternal, OnRemoteConnectionClosedCallback, OnRemoteConnectionClosedInfo>(ref data, out onRemoteConnectionClosedCallback, out onRemoteConnectionClosedInfo))
			{
				onRemoteConnectionClosedCallback(ref onRemoteConnectionClosedInfo);
			}
		}

		public Result ReceivePacket(ref ReceivePacketOptions options, ref ProductUserId outPeerId, ref SocketId outSocketId, out byte outChannel, ArraySegment<byte> outData, out uint outBytesWritten)
		{
			bool flag = outSocketId.PrepareForUpdate();
			IntPtr intPtr = Helper.AddPinnedBuffer(outSocketId.m_AllBytes);
			IntPtr intPtr2 = Helper.AddPinnedBuffer(outData);
			ReceivePacketOptionsInternal receivePacketOptionsInternal = new ReceivePacketOptionsInternal(ref options);
			Result result2;
			try
			{
				IntPtr zero = IntPtr.Zero;
				outChannel = Helper.GetDefault<byte>();
				outBytesWritten = 0U;
				Result result = Bindings.EOS_P2P_ReceivePacket(base.InnerHandle, ref receivePacketOptionsInternal, ref zero, intPtr, ref outChannel, intPtr2, ref outBytesWritten);
				if (outPeerId == null)
				{
					Helper.Get<ProductUserId>(zero, out outPeerId);
				}
				else if (outPeerId.InnerHandle != zero)
				{
					outPeerId.InnerHandle = zero;
				}
				outSocketId.CheckIfChanged(flag);
				result2 = result;
			}
			finally
			{
				Helper.Dispose(ref intPtr);
				Helper.Dispose(ref intPtr2);
				receivePacketOptionsInternal.Dispose();
			}
			return result2;
		}
	}
}
