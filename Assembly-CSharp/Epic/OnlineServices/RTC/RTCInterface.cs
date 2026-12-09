using System;
using Epic.OnlineServices.RTCAudio;
using Epic.OnlineServices.RTCData;

namespace Epic.OnlineServices.RTC
{
	public sealed class RTCInterface : Handle
	{
		public const int AddnotifydisconnectedApiLatest = 1;

		public const int AddnotifyparticipantstatuschangedApiLatest = 1;

		public const int AddnotifyroomstatisticsupdatedApiLatest = 1;

		public const int BlockparticipantApiLatest = 1;

		public const int JoinroomApiLatest = 1;

		public const int LeaveroomApiLatest = 1;

		public const int OptionApiLatest = 1;

		public const int OptionKeyMaxcharcount = 256;

		public const int OptionValueMaxcharcount = 256;

		public const int ParticipantmetadataApiLatest = 1;

		public const int ParticipantmetadataKeyMaxcharcount = 256;

		public const int ParticipantmetadataValueMaxcharcount = 256;

		public const int SetroomsettingApiLatest = 1;

		public const int SetsettingApiLatest = 1;

		public RTCInterface()
		{
		}

		public RTCInterface(IntPtr innerHandle)
			: base(innerHandle)
		{
		}

		public ulong AddNotifyDisconnected(ref AddNotifyDisconnectedOptions options, object clientData, OnDisconnectedCallback completionDelegate)
		{
			AddNotifyDisconnectedOptionsInternal addNotifyDisconnectedOptionsInternal = default(AddNotifyDisconnectedOptionsInternal);
			addNotifyDisconnectedOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnDisconnectedCallbackInternal onDisconnectedCallbackInternal = new OnDisconnectedCallbackInternal(RTCInterface.OnDisconnectedCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onDisconnectedCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_RTC_AddNotifyDisconnected(base.InnerHandle, ref addNotifyDisconnectedOptionsInternal, zero, onDisconnectedCallbackInternal);
			Helper.Dispose<AddNotifyDisconnectedOptionsInternal>(ref addNotifyDisconnectedOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public ulong AddNotifyParticipantStatusChanged(ref AddNotifyParticipantStatusChangedOptions options, object clientData, OnParticipantStatusChangedCallback completionDelegate)
		{
			AddNotifyParticipantStatusChangedOptionsInternal addNotifyParticipantStatusChangedOptionsInternal = default(AddNotifyParticipantStatusChangedOptionsInternal);
			addNotifyParticipantStatusChangedOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnParticipantStatusChangedCallbackInternal onParticipantStatusChangedCallbackInternal = new OnParticipantStatusChangedCallbackInternal(RTCInterface.OnParticipantStatusChangedCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onParticipantStatusChangedCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_RTC_AddNotifyParticipantStatusChanged(base.InnerHandle, ref addNotifyParticipantStatusChangedOptionsInternal, zero, onParticipantStatusChangedCallbackInternal);
			Helper.Dispose<AddNotifyParticipantStatusChangedOptionsInternal>(ref addNotifyParticipantStatusChangedOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public ulong AddNotifyRoomStatisticsUpdated(ref AddNotifyRoomStatisticsUpdatedOptions options, object clientData, OnRoomStatisticsUpdatedCallback statisticsUpdateHandler)
		{
			AddNotifyRoomStatisticsUpdatedOptionsInternal addNotifyRoomStatisticsUpdatedOptionsInternal = default(AddNotifyRoomStatisticsUpdatedOptionsInternal);
			addNotifyRoomStatisticsUpdatedOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnRoomStatisticsUpdatedCallbackInternal onRoomStatisticsUpdatedCallbackInternal = new OnRoomStatisticsUpdatedCallbackInternal(RTCInterface.OnRoomStatisticsUpdatedCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, statisticsUpdateHandler, onRoomStatisticsUpdatedCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_RTC_AddNotifyRoomStatisticsUpdated(base.InnerHandle, ref addNotifyRoomStatisticsUpdatedOptionsInternal, zero, onRoomStatisticsUpdatedCallbackInternal);
			Helper.Dispose<AddNotifyRoomStatisticsUpdatedOptionsInternal>(ref addNotifyRoomStatisticsUpdatedOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public void BlockParticipant(ref BlockParticipantOptions options, object clientData, OnBlockParticipantCallback completionDelegate)
		{
			BlockParticipantOptionsInternal blockParticipantOptionsInternal = default(BlockParticipantOptionsInternal);
			blockParticipantOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnBlockParticipantCallbackInternal onBlockParticipantCallbackInternal = new OnBlockParticipantCallbackInternal(RTCInterface.OnBlockParticipantCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onBlockParticipantCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_RTC_BlockParticipant(base.InnerHandle, ref blockParticipantOptionsInternal, zero, onBlockParticipantCallbackInternal);
			Helper.Dispose<BlockParticipantOptionsInternal>(ref blockParticipantOptionsInternal);
		}

		public RTCAudioInterface GetAudioInterface()
		{
			RTCAudioInterface rtcaudioInterface;
			Helper.Get<RTCAudioInterface>(Bindings.EOS_RTC_GetAudioInterface(base.InnerHandle), out rtcaudioInterface);
			return rtcaudioInterface;
		}

		public RTCDataInterface GetDataInterface()
		{
			RTCDataInterface rtcdataInterface;
			Helper.Get<RTCDataInterface>(Bindings.EOS_RTC_GetDataInterface(base.InnerHandle), out rtcdataInterface);
			return rtcdataInterface;
		}

		public void JoinRoom(ref JoinRoomOptions options, object clientData, OnJoinRoomCallback completionDelegate)
		{
			JoinRoomOptionsInternal joinRoomOptionsInternal = default(JoinRoomOptionsInternal);
			joinRoomOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnJoinRoomCallbackInternal onJoinRoomCallbackInternal = new OnJoinRoomCallbackInternal(RTCInterface.OnJoinRoomCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onJoinRoomCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_RTC_JoinRoom(base.InnerHandle, ref joinRoomOptionsInternal, zero, onJoinRoomCallbackInternal);
			Helper.Dispose<JoinRoomOptionsInternal>(ref joinRoomOptionsInternal);
		}

		public void LeaveRoom(ref LeaveRoomOptions options, object clientData, OnLeaveRoomCallback completionDelegate)
		{
			LeaveRoomOptionsInternal leaveRoomOptionsInternal = default(LeaveRoomOptionsInternal);
			leaveRoomOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnLeaveRoomCallbackInternal onLeaveRoomCallbackInternal = new OnLeaveRoomCallbackInternal(RTCInterface.OnLeaveRoomCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onLeaveRoomCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_RTC_LeaveRoom(base.InnerHandle, ref leaveRoomOptionsInternal, zero, onLeaveRoomCallbackInternal);
			Helper.Dispose<LeaveRoomOptionsInternal>(ref leaveRoomOptionsInternal);
		}

		public void RemoveNotifyDisconnected(ulong notificationId)
		{
			Bindings.EOS_RTC_RemoveNotifyDisconnected(base.InnerHandle, notificationId);
			Helper.RemoveCallbackByNotificationId(notificationId);
		}

		public void RemoveNotifyParticipantStatusChanged(ulong notificationId)
		{
			Bindings.EOS_RTC_RemoveNotifyParticipantStatusChanged(base.InnerHandle, notificationId);
			Helper.RemoveCallbackByNotificationId(notificationId);
		}

		public void RemoveNotifyRoomStatisticsUpdated(ulong notificationId)
		{
			Bindings.EOS_RTC_RemoveNotifyRoomStatisticsUpdated(base.InnerHandle, notificationId);
			Helper.RemoveCallbackByNotificationId(notificationId);
		}

		public Result SetRoomSetting(ref SetRoomSettingOptions options)
		{
			SetRoomSettingOptionsInternal setRoomSettingOptionsInternal = default(SetRoomSettingOptionsInternal);
			setRoomSettingOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_RTC_SetRoomSetting(base.InnerHandle, ref setRoomSettingOptionsInternal);
			Helper.Dispose<SetRoomSettingOptionsInternal>(ref setRoomSettingOptionsInternal);
			return result;
		}

		public Result SetSetting(ref SetSettingOptions options)
		{
			SetSettingOptionsInternal setSettingOptionsInternal = default(SetSettingOptionsInternal);
			setSettingOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_RTC_SetSetting(base.InnerHandle, ref setSettingOptionsInternal);
			Helper.Dispose<SetSettingOptionsInternal>(ref setSettingOptionsInternal);
			return result;
		}

		[MonoPInvokeCallback(typeof(OnBlockParticipantCallbackInternal))]
		internal static void OnBlockParticipantCallbackInternalImplementation(ref BlockParticipantCallbackInfoInternal data)
		{
			OnBlockParticipantCallback onBlockParticipantCallback;
			BlockParticipantCallbackInfo blockParticipantCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<BlockParticipantCallbackInfoInternal, OnBlockParticipantCallback, BlockParticipantCallbackInfo>(ref data, out onBlockParticipantCallback, out blockParticipantCallbackInfo))
			{
				onBlockParticipantCallback(ref blockParticipantCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnDisconnectedCallbackInternal))]
		internal static void OnDisconnectedCallbackInternalImplementation(ref DisconnectedCallbackInfoInternal data)
		{
			OnDisconnectedCallback onDisconnectedCallback;
			DisconnectedCallbackInfo disconnectedCallbackInfo;
			if (Helper.TryGetCallback<DisconnectedCallbackInfoInternal, OnDisconnectedCallback, DisconnectedCallbackInfo>(ref data, out onDisconnectedCallback, out disconnectedCallbackInfo))
			{
				onDisconnectedCallback(ref disconnectedCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnJoinRoomCallbackInternal))]
		internal static void OnJoinRoomCallbackInternalImplementation(ref JoinRoomCallbackInfoInternal data)
		{
			OnJoinRoomCallback onJoinRoomCallback;
			JoinRoomCallbackInfo joinRoomCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<JoinRoomCallbackInfoInternal, OnJoinRoomCallback, JoinRoomCallbackInfo>(ref data, out onJoinRoomCallback, out joinRoomCallbackInfo))
			{
				onJoinRoomCallback(ref joinRoomCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnLeaveRoomCallbackInternal))]
		internal static void OnLeaveRoomCallbackInternalImplementation(ref LeaveRoomCallbackInfoInternal data)
		{
			OnLeaveRoomCallback onLeaveRoomCallback;
			LeaveRoomCallbackInfo leaveRoomCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<LeaveRoomCallbackInfoInternal, OnLeaveRoomCallback, LeaveRoomCallbackInfo>(ref data, out onLeaveRoomCallback, out leaveRoomCallbackInfo))
			{
				onLeaveRoomCallback(ref leaveRoomCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnParticipantStatusChangedCallbackInternal))]
		internal static void OnParticipantStatusChangedCallbackInternalImplementation(ref ParticipantStatusChangedCallbackInfoInternal data)
		{
			OnParticipantStatusChangedCallback onParticipantStatusChangedCallback;
			ParticipantStatusChangedCallbackInfo participantStatusChangedCallbackInfo;
			if (Helper.TryGetCallback<ParticipantStatusChangedCallbackInfoInternal, OnParticipantStatusChangedCallback, ParticipantStatusChangedCallbackInfo>(ref data, out onParticipantStatusChangedCallback, out participantStatusChangedCallbackInfo))
			{
				onParticipantStatusChangedCallback(ref participantStatusChangedCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnRoomStatisticsUpdatedCallbackInternal))]
		internal static void OnRoomStatisticsUpdatedCallbackInternalImplementation(ref RoomStatisticsUpdatedInfoInternal data)
		{
			OnRoomStatisticsUpdatedCallback onRoomStatisticsUpdatedCallback;
			RoomStatisticsUpdatedInfo roomStatisticsUpdatedInfo;
			if (Helper.TryGetCallback<RoomStatisticsUpdatedInfoInternal, OnRoomStatisticsUpdatedCallback, RoomStatisticsUpdatedInfo>(ref data, out onRoomStatisticsUpdatedCallback, out roomStatisticsUpdatedInfo))
			{
				onRoomStatisticsUpdatedCallback(ref roomStatisticsUpdatedInfo);
			}
		}
	}
}
