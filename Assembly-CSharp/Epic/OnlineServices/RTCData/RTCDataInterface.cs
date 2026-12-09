using System;

namespace Epic.OnlineServices.RTCData
{
	public sealed class RTCDataInterface : Handle
	{
		public const int AddnotifydatareceivedApiLatest = 1;

		public const int AddnotifyparticipantupdatedApiLatest = 1;

		public const int MaxPacketSize = 1170;

		public const int SenddataApiLatest = 1;

		public const int UpdatereceivingApiLatest = 1;

		public const int UpdatesendingApiLatest = 1;

		public RTCDataInterface()
		{
		}

		public RTCDataInterface(IntPtr innerHandle)
			: base(innerHandle)
		{
		}

		public ulong AddNotifyDataReceived(ref AddNotifyDataReceivedOptions options, object clientData, OnDataReceivedCallback completionDelegate)
		{
			AddNotifyDataReceivedOptionsInternal addNotifyDataReceivedOptionsInternal = default(AddNotifyDataReceivedOptionsInternal);
			addNotifyDataReceivedOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnDataReceivedCallbackInternal onDataReceivedCallbackInternal = new OnDataReceivedCallbackInternal(RTCDataInterface.OnDataReceivedCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onDataReceivedCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_RTCData_AddNotifyDataReceived(base.InnerHandle, ref addNotifyDataReceivedOptionsInternal, zero, onDataReceivedCallbackInternal);
			Helper.Dispose<AddNotifyDataReceivedOptionsInternal>(ref addNotifyDataReceivedOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public ulong AddNotifyParticipantUpdated(ref AddNotifyParticipantUpdatedOptions options, object clientData, OnParticipantUpdatedCallback completionDelegate)
		{
			AddNotifyParticipantUpdatedOptionsInternal addNotifyParticipantUpdatedOptionsInternal = default(AddNotifyParticipantUpdatedOptionsInternal);
			addNotifyParticipantUpdatedOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnParticipantUpdatedCallbackInternal onParticipantUpdatedCallbackInternal = new OnParticipantUpdatedCallbackInternal(RTCDataInterface.OnParticipantUpdatedCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onParticipantUpdatedCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_RTCData_AddNotifyParticipantUpdated(base.InnerHandle, ref addNotifyParticipantUpdatedOptionsInternal, zero, onParticipantUpdatedCallbackInternal);
			Helper.Dispose<AddNotifyParticipantUpdatedOptionsInternal>(ref addNotifyParticipantUpdatedOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public void RemoveNotifyDataReceived(ulong notificationId)
		{
			Bindings.EOS_RTCData_RemoveNotifyDataReceived(base.InnerHandle, notificationId);
			Helper.RemoveCallbackByNotificationId(notificationId);
		}

		public void RemoveNotifyParticipantUpdated(ulong notificationId)
		{
			Bindings.EOS_RTCData_RemoveNotifyParticipantUpdated(base.InnerHandle, notificationId);
			Helper.RemoveCallbackByNotificationId(notificationId);
		}

		public Result SendData(ref SendDataOptions options)
		{
			SendDataOptionsInternal sendDataOptionsInternal = default(SendDataOptionsInternal);
			sendDataOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_RTCData_SendData(base.InnerHandle, ref sendDataOptionsInternal);
			Helper.Dispose<SendDataOptionsInternal>(ref sendDataOptionsInternal);
			return result;
		}

		public void UpdateReceiving(ref UpdateReceivingOptions options, object clientData, OnUpdateReceivingCallback completionDelegate)
		{
			UpdateReceivingOptionsInternal updateReceivingOptionsInternal = default(UpdateReceivingOptionsInternal);
			updateReceivingOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnUpdateReceivingCallbackInternal onUpdateReceivingCallbackInternal = new OnUpdateReceivingCallbackInternal(RTCDataInterface.OnUpdateReceivingCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onUpdateReceivingCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_RTCData_UpdateReceiving(base.InnerHandle, ref updateReceivingOptionsInternal, zero, onUpdateReceivingCallbackInternal);
			Helper.Dispose<UpdateReceivingOptionsInternal>(ref updateReceivingOptionsInternal);
		}

		public void UpdateSending(ref UpdateSendingOptions options, object clientData, OnUpdateSendingCallback completionDelegate)
		{
			UpdateSendingOptionsInternal updateSendingOptionsInternal = default(UpdateSendingOptionsInternal);
			updateSendingOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnUpdateSendingCallbackInternal onUpdateSendingCallbackInternal = new OnUpdateSendingCallbackInternal(RTCDataInterface.OnUpdateSendingCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onUpdateSendingCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_RTCData_UpdateSending(base.InnerHandle, ref updateSendingOptionsInternal, zero, onUpdateSendingCallbackInternal);
			Helper.Dispose<UpdateSendingOptionsInternal>(ref updateSendingOptionsInternal);
		}

		[MonoPInvokeCallback(typeof(OnDataReceivedCallbackInternal))]
		internal static void OnDataReceivedCallbackInternalImplementation(ref DataReceivedCallbackInfoInternal data)
		{
			OnDataReceivedCallback onDataReceivedCallback;
			DataReceivedCallbackInfo dataReceivedCallbackInfo;
			if (Helper.TryGetCallback<DataReceivedCallbackInfoInternal, OnDataReceivedCallback, DataReceivedCallbackInfo>(ref data, out onDataReceivedCallback, out dataReceivedCallbackInfo))
			{
				onDataReceivedCallback(ref dataReceivedCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnParticipantUpdatedCallbackInternal))]
		internal static void OnParticipantUpdatedCallbackInternalImplementation(ref ParticipantUpdatedCallbackInfoInternal data)
		{
			OnParticipantUpdatedCallback onParticipantUpdatedCallback;
			ParticipantUpdatedCallbackInfo participantUpdatedCallbackInfo;
			if (Helper.TryGetCallback<ParticipantUpdatedCallbackInfoInternal, OnParticipantUpdatedCallback, ParticipantUpdatedCallbackInfo>(ref data, out onParticipantUpdatedCallback, out participantUpdatedCallbackInfo))
			{
				onParticipantUpdatedCallback(ref participantUpdatedCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnUpdateReceivingCallbackInternal))]
		internal static void OnUpdateReceivingCallbackInternalImplementation(ref UpdateReceivingCallbackInfoInternal data)
		{
			OnUpdateReceivingCallback onUpdateReceivingCallback;
			UpdateReceivingCallbackInfo updateReceivingCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<UpdateReceivingCallbackInfoInternal, OnUpdateReceivingCallback, UpdateReceivingCallbackInfo>(ref data, out onUpdateReceivingCallback, out updateReceivingCallbackInfo))
			{
				onUpdateReceivingCallback(ref updateReceivingCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnUpdateSendingCallbackInternal))]
		internal static void OnUpdateSendingCallbackInternalImplementation(ref UpdateSendingCallbackInfoInternal data)
		{
			OnUpdateSendingCallback onUpdateSendingCallback;
			UpdateSendingCallbackInfo updateSendingCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<UpdateSendingCallbackInfoInternal, OnUpdateSendingCallback, UpdateSendingCallbackInfo>(ref data, out onUpdateSendingCallback, out updateSendingCallbackInfo))
			{
				onUpdateSendingCallback(ref updateSendingCallbackInfo);
			}
		}
	}
}
