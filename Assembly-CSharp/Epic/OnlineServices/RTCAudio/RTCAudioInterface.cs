using System;

namespace Epic.OnlineServices.RTCAudio
{
	public sealed class RTCAudioInterface : Handle
	{
		public const int AddnotifyaudiobeforerenderApiLatest = 1;

		public const int AddnotifyaudiobeforesendApiLatest = 1;

		public const int AddnotifyaudiodeviceschangedApiLatest = 1;

		public const int AddnotifyaudioinputstateApiLatest = 1;

		public const int AddnotifyaudiooutputstateApiLatest = 1;

		public const int AddnotifyparticipantupdatedApiLatest = 1;

		public const int AudiobufferApiLatest = 1;

		public const int AudioinputdeviceinfoApiLatest = 1;

		public const int AudiooutputdeviceinfoApiLatest = 1;

		public const int CopyinputdeviceinformationbyindexApiLatest = 1;

		public const int CopyoutputdeviceinformationbyindexApiLatest = 1;

		public const int GetaudioinputdevicebyindexApiLatest = 1;

		public const int GetaudioinputdevicescountApiLatest = 1;

		public const int GetaudiooutputdevicebyindexApiLatest = 1;

		public const int GetaudiooutputdevicescountApiLatest = 1;

		public const int GetinputdevicescountApiLatest = 1;

		public const int GetoutputdevicescountApiLatest = 1;

		public const int InputdeviceinformationApiLatest = 1;

		public const int OutputdeviceinformationApiLatest = 1;

		public const int QueryinputdevicesinformationApiLatest = 1;

		public const int QueryoutputdevicesinformationApiLatest = 1;

		public const int RegisterplatformaudiouserApiLatest = 1;

		public const int RegisterplatformuserApiLatest = 1;

		public const int SendaudioApiLatest = 1;

		public const int SetaudioinputsettingsApiLatest = 1;

		public const int SetaudiooutputsettingsApiLatest = 1;

		public const int SetinputdevicesettingsApiLatest = 1;

		public const int SetoutputdevicesettingsApiLatest = 1;

		public const int UnregisterplatformaudiouserApiLatest = 1;

		public const int UnregisterplatformuserApiLatest = 1;

		public const int UpdateparticipantvolumeApiLatest = 1;

		public const int UpdatereceivingApiLatest = 1;

		public const int UpdatereceivingvolumeApiLatest = 1;

		public const int UpdatesendingApiLatest = 1;

		public const int UpdatesendingvolumeApiLatest = 1;

		public RTCAudioInterface()
		{
		}

		public RTCAudioInterface(IntPtr innerHandle)
			: base(innerHandle)
		{
		}

		public ulong AddNotifyAudioBeforeRender(ref AddNotifyAudioBeforeRenderOptions options, object clientData, OnAudioBeforeRenderCallback completionDelegate)
		{
			AddNotifyAudioBeforeRenderOptionsInternal addNotifyAudioBeforeRenderOptionsInternal = default(AddNotifyAudioBeforeRenderOptionsInternal);
			addNotifyAudioBeforeRenderOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnAudioBeforeRenderCallbackInternal onAudioBeforeRenderCallbackInternal = new OnAudioBeforeRenderCallbackInternal(RTCAudioInterface.OnAudioBeforeRenderCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onAudioBeforeRenderCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_RTCAudio_AddNotifyAudioBeforeRender(base.InnerHandle, ref addNotifyAudioBeforeRenderOptionsInternal, zero, onAudioBeforeRenderCallbackInternal);
			Helper.Dispose<AddNotifyAudioBeforeRenderOptionsInternal>(ref addNotifyAudioBeforeRenderOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public ulong AddNotifyAudioBeforeSend(ref AddNotifyAudioBeforeSendOptions options, object clientData, OnAudioBeforeSendCallback completionDelegate)
		{
			AddNotifyAudioBeforeSendOptionsInternal addNotifyAudioBeforeSendOptionsInternal = default(AddNotifyAudioBeforeSendOptionsInternal);
			addNotifyAudioBeforeSendOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnAudioBeforeSendCallbackInternal onAudioBeforeSendCallbackInternal = new OnAudioBeforeSendCallbackInternal(RTCAudioInterface.OnAudioBeforeSendCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onAudioBeforeSendCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_RTCAudio_AddNotifyAudioBeforeSend(base.InnerHandle, ref addNotifyAudioBeforeSendOptionsInternal, zero, onAudioBeforeSendCallbackInternal);
			Helper.Dispose<AddNotifyAudioBeforeSendOptionsInternal>(ref addNotifyAudioBeforeSendOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public ulong AddNotifyAudioDevicesChanged(ref AddNotifyAudioDevicesChangedOptions options, object clientData, OnAudioDevicesChangedCallback completionDelegate)
		{
			AddNotifyAudioDevicesChangedOptionsInternal addNotifyAudioDevicesChangedOptionsInternal = default(AddNotifyAudioDevicesChangedOptionsInternal);
			addNotifyAudioDevicesChangedOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnAudioDevicesChangedCallbackInternal onAudioDevicesChangedCallbackInternal = new OnAudioDevicesChangedCallbackInternal(RTCAudioInterface.OnAudioDevicesChangedCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onAudioDevicesChangedCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_RTCAudio_AddNotifyAudioDevicesChanged(base.InnerHandle, ref addNotifyAudioDevicesChangedOptionsInternal, zero, onAudioDevicesChangedCallbackInternal);
			Helper.Dispose<AddNotifyAudioDevicesChangedOptionsInternal>(ref addNotifyAudioDevicesChangedOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public ulong AddNotifyAudioInputState(ref AddNotifyAudioInputStateOptions options, object clientData, OnAudioInputStateCallback completionDelegate)
		{
			AddNotifyAudioInputStateOptionsInternal addNotifyAudioInputStateOptionsInternal = default(AddNotifyAudioInputStateOptionsInternal);
			addNotifyAudioInputStateOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnAudioInputStateCallbackInternal onAudioInputStateCallbackInternal = new OnAudioInputStateCallbackInternal(RTCAudioInterface.OnAudioInputStateCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onAudioInputStateCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_RTCAudio_AddNotifyAudioInputState(base.InnerHandle, ref addNotifyAudioInputStateOptionsInternal, zero, onAudioInputStateCallbackInternal);
			Helper.Dispose<AddNotifyAudioInputStateOptionsInternal>(ref addNotifyAudioInputStateOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public ulong AddNotifyAudioOutputState(ref AddNotifyAudioOutputStateOptions options, object clientData, OnAudioOutputStateCallback completionDelegate)
		{
			AddNotifyAudioOutputStateOptionsInternal addNotifyAudioOutputStateOptionsInternal = default(AddNotifyAudioOutputStateOptionsInternal);
			addNotifyAudioOutputStateOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnAudioOutputStateCallbackInternal onAudioOutputStateCallbackInternal = new OnAudioOutputStateCallbackInternal(RTCAudioInterface.OnAudioOutputStateCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onAudioOutputStateCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_RTCAudio_AddNotifyAudioOutputState(base.InnerHandle, ref addNotifyAudioOutputStateOptionsInternal, zero, onAudioOutputStateCallbackInternal);
			Helper.Dispose<AddNotifyAudioOutputStateOptionsInternal>(ref addNotifyAudioOutputStateOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public ulong AddNotifyParticipantUpdated(ref AddNotifyParticipantUpdatedOptions options, object clientData, OnParticipantUpdatedCallback completionDelegate)
		{
			AddNotifyParticipantUpdatedOptionsInternal addNotifyParticipantUpdatedOptionsInternal = default(AddNotifyParticipantUpdatedOptionsInternal);
			addNotifyParticipantUpdatedOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnParticipantUpdatedCallbackInternal onParticipantUpdatedCallbackInternal = new OnParticipantUpdatedCallbackInternal(RTCAudioInterface.OnParticipantUpdatedCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onParticipantUpdatedCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_RTCAudio_AddNotifyParticipantUpdated(base.InnerHandle, ref addNotifyParticipantUpdatedOptionsInternal, zero, onParticipantUpdatedCallbackInternal);
			Helper.Dispose<AddNotifyParticipantUpdatedOptionsInternal>(ref addNotifyParticipantUpdatedOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public Result CopyInputDeviceInformationByIndex(ref CopyInputDeviceInformationByIndexOptions options, out InputDeviceInformation? outInputDeviceInformation)
		{
			CopyInputDeviceInformationByIndexOptionsInternal copyInputDeviceInformationByIndexOptionsInternal = default(CopyInputDeviceInformationByIndexOptionsInternal);
			copyInputDeviceInformationByIndexOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_RTCAudio_CopyInputDeviceInformationByIndex(base.InnerHandle, ref copyInputDeviceInformationByIndexOptionsInternal, ref zero);
			Helper.Dispose<CopyInputDeviceInformationByIndexOptionsInternal>(ref copyInputDeviceInformationByIndexOptionsInternal);
			Helper.Get<InputDeviceInformationInternal, InputDeviceInformation>(zero, out outInputDeviceInformation);
			if (outInputDeviceInformation != null)
			{
				Bindings.EOS_RTCAudio_InputDeviceInformation_Release(zero);
			}
			return result;
		}

		public Result CopyOutputDeviceInformationByIndex(ref CopyOutputDeviceInformationByIndexOptions options, out OutputDeviceInformation? outOutputDeviceInformation)
		{
			CopyOutputDeviceInformationByIndexOptionsInternal copyOutputDeviceInformationByIndexOptionsInternal = default(CopyOutputDeviceInformationByIndexOptionsInternal);
			copyOutputDeviceInformationByIndexOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_RTCAudio_CopyOutputDeviceInformationByIndex(base.InnerHandle, ref copyOutputDeviceInformationByIndexOptionsInternal, ref zero);
			Helper.Dispose<CopyOutputDeviceInformationByIndexOptionsInternal>(ref copyOutputDeviceInformationByIndexOptionsInternal);
			Helper.Get<OutputDeviceInformationInternal, OutputDeviceInformation>(zero, out outOutputDeviceInformation);
			if (outOutputDeviceInformation != null)
			{
				Bindings.EOS_RTCAudio_OutputDeviceInformation_Release(zero);
			}
			return result;
		}

		public AudioInputDeviceInfo? GetAudioInputDeviceByIndex(ref GetAudioInputDeviceByIndexOptions options)
		{
			GetAudioInputDeviceByIndexOptionsInternal getAudioInputDeviceByIndexOptionsInternal = default(GetAudioInputDeviceByIndexOptionsInternal);
			getAudioInputDeviceByIndexOptionsInternal.Set(ref options);
			IntPtr intPtr = Bindings.EOS_RTCAudio_GetAudioInputDeviceByIndex(base.InnerHandle, ref getAudioInputDeviceByIndexOptionsInternal);
			Helper.Dispose<GetAudioInputDeviceByIndexOptionsInternal>(ref getAudioInputDeviceByIndexOptionsInternal);
			AudioInputDeviceInfo? audioInputDeviceInfo;
			Helper.Get<AudioInputDeviceInfoInternal, AudioInputDeviceInfo>(intPtr, out audioInputDeviceInfo);
			return audioInputDeviceInfo;
		}

		public uint GetAudioInputDevicesCount(ref GetAudioInputDevicesCountOptions options)
		{
			GetAudioInputDevicesCountOptionsInternal getAudioInputDevicesCountOptionsInternal = default(GetAudioInputDevicesCountOptionsInternal);
			getAudioInputDevicesCountOptionsInternal.Set(ref options);
			uint num = Bindings.EOS_RTCAudio_GetAudioInputDevicesCount(base.InnerHandle, ref getAudioInputDevicesCountOptionsInternal);
			Helper.Dispose<GetAudioInputDevicesCountOptionsInternal>(ref getAudioInputDevicesCountOptionsInternal);
			return num;
		}

		public AudioOutputDeviceInfo? GetAudioOutputDeviceByIndex(ref GetAudioOutputDeviceByIndexOptions options)
		{
			GetAudioOutputDeviceByIndexOptionsInternal getAudioOutputDeviceByIndexOptionsInternal = default(GetAudioOutputDeviceByIndexOptionsInternal);
			getAudioOutputDeviceByIndexOptionsInternal.Set(ref options);
			IntPtr intPtr = Bindings.EOS_RTCAudio_GetAudioOutputDeviceByIndex(base.InnerHandle, ref getAudioOutputDeviceByIndexOptionsInternal);
			Helper.Dispose<GetAudioOutputDeviceByIndexOptionsInternal>(ref getAudioOutputDeviceByIndexOptionsInternal);
			AudioOutputDeviceInfo? audioOutputDeviceInfo;
			Helper.Get<AudioOutputDeviceInfoInternal, AudioOutputDeviceInfo>(intPtr, out audioOutputDeviceInfo);
			return audioOutputDeviceInfo;
		}

		public uint GetAudioOutputDevicesCount(ref GetAudioOutputDevicesCountOptions options)
		{
			GetAudioOutputDevicesCountOptionsInternal getAudioOutputDevicesCountOptionsInternal = default(GetAudioOutputDevicesCountOptionsInternal);
			getAudioOutputDevicesCountOptionsInternal.Set(ref options);
			uint num = Bindings.EOS_RTCAudio_GetAudioOutputDevicesCount(base.InnerHandle, ref getAudioOutputDevicesCountOptionsInternal);
			Helper.Dispose<GetAudioOutputDevicesCountOptionsInternal>(ref getAudioOutputDevicesCountOptionsInternal);
			return num;
		}

		public uint GetInputDevicesCount(ref GetInputDevicesCountOptions options)
		{
			GetInputDevicesCountOptionsInternal getInputDevicesCountOptionsInternal = default(GetInputDevicesCountOptionsInternal);
			getInputDevicesCountOptionsInternal.Set(ref options);
			uint num = Bindings.EOS_RTCAudio_GetInputDevicesCount(base.InnerHandle, ref getInputDevicesCountOptionsInternal);
			Helper.Dispose<GetInputDevicesCountOptionsInternal>(ref getInputDevicesCountOptionsInternal);
			return num;
		}

		public uint GetOutputDevicesCount(ref GetOutputDevicesCountOptions options)
		{
			GetOutputDevicesCountOptionsInternal getOutputDevicesCountOptionsInternal = default(GetOutputDevicesCountOptionsInternal);
			getOutputDevicesCountOptionsInternal.Set(ref options);
			uint num = Bindings.EOS_RTCAudio_GetOutputDevicesCount(base.InnerHandle, ref getOutputDevicesCountOptionsInternal);
			Helper.Dispose<GetOutputDevicesCountOptionsInternal>(ref getOutputDevicesCountOptionsInternal);
			return num;
		}

		public void QueryInputDevicesInformation(ref QueryInputDevicesInformationOptions options, object clientData, OnQueryInputDevicesInformationCallback completionDelegate)
		{
			QueryInputDevicesInformationOptionsInternal queryInputDevicesInformationOptionsInternal = default(QueryInputDevicesInformationOptionsInternal);
			queryInputDevicesInformationOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnQueryInputDevicesInformationCallbackInternal onQueryInputDevicesInformationCallbackInternal = new OnQueryInputDevicesInformationCallbackInternal(RTCAudioInterface.OnQueryInputDevicesInformationCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onQueryInputDevicesInformationCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_RTCAudio_QueryInputDevicesInformation(base.InnerHandle, ref queryInputDevicesInformationOptionsInternal, zero, onQueryInputDevicesInformationCallbackInternal);
			Helper.Dispose<QueryInputDevicesInformationOptionsInternal>(ref queryInputDevicesInformationOptionsInternal);
		}

		public void QueryOutputDevicesInformation(ref QueryOutputDevicesInformationOptions options, object clientData, OnQueryOutputDevicesInformationCallback completionDelegate)
		{
			QueryOutputDevicesInformationOptionsInternal queryOutputDevicesInformationOptionsInternal = default(QueryOutputDevicesInformationOptionsInternal);
			queryOutputDevicesInformationOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnQueryOutputDevicesInformationCallbackInternal onQueryOutputDevicesInformationCallbackInternal = new OnQueryOutputDevicesInformationCallbackInternal(RTCAudioInterface.OnQueryOutputDevicesInformationCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onQueryOutputDevicesInformationCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_RTCAudio_QueryOutputDevicesInformation(base.InnerHandle, ref queryOutputDevicesInformationOptionsInternal, zero, onQueryOutputDevicesInformationCallbackInternal);
			Helper.Dispose<QueryOutputDevicesInformationOptionsInternal>(ref queryOutputDevicesInformationOptionsInternal);
		}

		public Result RegisterPlatformAudioUser(ref RegisterPlatformAudioUserOptions options)
		{
			RegisterPlatformAudioUserOptionsInternal registerPlatformAudioUserOptionsInternal = default(RegisterPlatformAudioUserOptionsInternal);
			registerPlatformAudioUserOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_RTCAudio_RegisterPlatformAudioUser(base.InnerHandle, ref registerPlatformAudioUserOptionsInternal);
			Helper.Dispose<RegisterPlatformAudioUserOptionsInternal>(ref registerPlatformAudioUserOptionsInternal);
			return result;
		}

		public void RegisterPlatformUser(ref RegisterPlatformUserOptions options, object clientData, OnRegisterPlatformUserCallback completionDelegate)
		{
			RegisterPlatformUserOptionsInternal registerPlatformUserOptionsInternal = default(RegisterPlatformUserOptionsInternal);
			registerPlatformUserOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnRegisterPlatformUserCallbackInternal onRegisterPlatformUserCallbackInternal = new OnRegisterPlatformUserCallbackInternal(RTCAudioInterface.OnRegisterPlatformUserCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onRegisterPlatformUserCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_RTCAudio_RegisterPlatformUser(base.InnerHandle, ref registerPlatformUserOptionsInternal, zero, onRegisterPlatformUserCallbackInternal);
			Helper.Dispose<RegisterPlatformUserOptionsInternal>(ref registerPlatformUserOptionsInternal);
		}

		public void RemoveNotifyAudioBeforeRender(ulong notificationId)
		{
			Bindings.EOS_RTCAudio_RemoveNotifyAudioBeforeRender(base.InnerHandle, notificationId);
			Helper.RemoveCallbackByNotificationId(notificationId);
		}

		public void RemoveNotifyAudioBeforeSend(ulong notificationId)
		{
			Bindings.EOS_RTCAudio_RemoveNotifyAudioBeforeSend(base.InnerHandle, notificationId);
			Helper.RemoveCallbackByNotificationId(notificationId);
		}

		public void RemoveNotifyAudioDevicesChanged(ulong notificationId)
		{
			Bindings.EOS_RTCAudio_RemoveNotifyAudioDevicesChanged(base.InnerHandle, notificationId);
			Helper.RemoveCallbackByNotificationId(notificationId);
		}

		public void RemoveNotifyAudioInputState(ulong notificationId)
		{
			Bindings.EOS_RTCAudio_RemoveNotifyAudioInputState(base.InnerHandle, notificationId);
			Helper.RemoveCallbackByNotificationId(notificationId);
		}

		public void RemoveNotifyAudioOutputState(ulong notificationId)
		{
			Bindings.EOS_RTCAudio_RemoveNotifyAudioOutputState(base.InnerHandle, notificationId);
			Helper.RemoveCallbackByNotificationId(notificationId);
		}

		public void RemoveNotifyParticipantUpdated(ulong notificationId)
		{
			Bindings.EOS_RTCAudio_RemoveNotifyParticipantUpdated(base.InnerHandle, notificationId);
			Helper.RemoveCallbackByNotificationId(notificationId);
		}

		public Result SendAudio(ref SendAudioOptions options)
		{
			SendAudioOptionsInternal sendAudioOptionsInternal = default(SendAudioOptionsInternal);
			sendAudioOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_RTCAudio_SendAudio(base.InnerHandle, ref sendAudioOptionsInternal);
			Helper.Dispose<SendAudioOptionsInternal>(ref sendAudioOptionsInternal);
			return result;
		}

		public Result SetAudioInputSettings(ref SetAudioInputSettingsOptions options)
		{
			SetAudioInputSettingsOptionsInternal setAudioInputSettingsOptionsInternal = default(SetAudioInputSettingsOptionsInternal);
			setAudioInputSettingsOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_RTCAudio_SetAudioInputSettings(base.InnerHandle, ref setAudioInputSettingsOptionsInternal);
			Helper.Dispose<SetAudioInputSettingsOptionsInternal>(ref setAudioInputSettingsOptionsInternal);
			return result;
		}

		public Result SetAudioOutputSettings(ref SetAudioOutputSettingsOptions options)
		{
			SetAudioOutputSettingsOptionsInternal setAudioOutputSettingsOptionsInternal = default(SetAudioOutputSettingsOptionsInternal);
			setAudioOutputSettingsOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_RTCAudio_SetAudioOutputSettings(base.InnerHandle, ref setAudioOutputSettingsOptionsInternal);
			Helper.Dispose<SetAudioOutputSettingsOptionsInternal>(ref setAudioOutputSettingsOptionsInternal);
			return result;
		}

		public void SetInputDeviceSettings(ref SetInputDeviceSettingsOptions options, object clientData, OnSetInputDeviceSettingsCallback completionDelegate)
		{
			SetInputDeviceSettingsOptionsInternal setInputDeviceSettingsOptionsInternal = default(SetInputDeviceSettingsOptionsInternal);
			setInputDeviceSettingsOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnSetInputDeviceSettingsCallbackInternal onSetInputDeviceSettingsCallbackInternal = new OnSetInputDeviceSettingsCallbackInternal(RTCAudioInterface.OnSetInputDeviceSettingsCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onSetInputDeviceSettingsCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_RTCAudio_SetInputDeviceSettings(base.InnerHandle, ref setInputDeviceSettingsOptionsInternal, zero, onSetInputDeviceSettingsCallbackInternal);
			Helper.Dispose<SetInputDeviceSettingsOptionsInternal>(ref setInputDeviceSettingsOptionsInternal);
		}

		public void SetOutputDeviceSettings(ref SetOutputDeviceSettingsOptions options, object clientData, OnSetOutputDeviceSettingsCallback completionDelegate)
		{
			SetOutputDeviceSettingsOptionsInternal setOutputDeviceSettingsOptionsInternal = default(SetOutputDeviceSettingsOptionsInternal);
			setOutputDeviceSettingsOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnSetOutputDeviceSettingsCallbackInternal onSetOutputDeviceSettingsCallbackInternal = new OnSetOutputDeviceSettingsCallbackInternal(RTCAudioInterface.OnSetOutputDeviceSettingsCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onSetOutputDeviceSettingsCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_RTCAudio_SetOutputDeviceSettings(base.InnerHandle, ref setOutputDeviceSettingsOptionsInternal, zero, onSetOutputDeviceSettingsCallbackInternal);
			Helper.Dispose<SetOutputDeviceSettingsOptionsInternal>(ref setOutputDeviceSettingsOptionsInternal);
		}

		public Result UnregisterPlatformAudioUser(ref UnregisterPlatformAudioUserOptions options)
		{
			UnregisterPlatformAudioUserOptionsInternal unregisterPlatformAudioUserOptionsInternal = default(UnregisterPlatformAudioUserOptionsInternal);
			unregisterPlatformAudioUserOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_RTCAudio_UnregisterPlatformAudioUser(base.InnerHandle, ref unregisterPlatformAudioUserOptionsInternal);
			Helper.Dispose<UnregisterPlatformAudioUserOptionsInternal>(ref unregisterPlatformAudioUserOptionsInternal);
			return result;
		}

		public void UnregisterPlatformUser(ref UnregisterPlatformUserOptions options, object clientData, OnUnregisterPlatformUserCallback completionDelegate)
		{
			UnregisterPlatformUserOptionsInternal unregisterPlatformUserOptionsInternal = default(UnregisterPlatformUserOptionsInternal);
			unregisterPlatformUserOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnUnregisterPlatformUserCallbackInternal onUnregisterPlatformUserCallbackInternal = new OnUnregisterPlatformUserCallbackInternal(RTCAudioInterface.OnUnregisterPlatformUserCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onUnregisterPlatformUserCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_RTCAudio_UnregisterPlatformUser(base.InnerHandle, ref unregisterPlatformUserOptionsInternal, zero, onUnregisterPlatformUserCallbackInternal);
			Helper.Dispose<UnregisterPlatformUserOptionsInternal>(ref unregisterPlatformUserOptionsInternal);
		}

		public void UpdateParticipantVolume(ref UpdateParticipantVolumeOptions options, object clientData, OnUpdateParticipantVolumeCallback completionDelegate)
		{
			UpdateParticipantVolumeOptionsInternal updateParticipantVolumeOptionsInternal = default(UpdateParticipantVolumeOptionsInternal);
			updateParticipantVolumeOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnUpdateParticipantVolumeCallbackInternal onUpdateParticipantVolumeCallbackInternal = new OnUpdateParticipantVolumeCallbackInternal(RTCAudioInterface.OnUpdateParticipantVolumeCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onUpdateParticipantVolumeCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_RTCAudio_UpdateParticipantVolume(base.InnerHandle, ref updateParticipantVolumeOptionsInternal, zero, onUpdateParticipantVolumeCallbackInternal);
			Helper.Dispose<UpdateParticipantVolumeOptionsInternal>(ref updateParticipantVolumeOptionsInternal);
		}

		public void UpdateReceiving(ref UpdateReceivingOptions options, object clientData, OnUpdateReceivingCallback completionDelegate)
		{
			UpdateReceivingOptionsInternal updateReceivingOptionsInternal = default(UpdateReceivingOptionsInternal);
			updateReceivingOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnUpdateReceivingCallbackInternal onUpdateReceivingCallbackInternal = new OnUpdateReceivingCallbackInternal(RTCAudioInterface.OnUpdateReceivingCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onUpdateReceivingCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_RTCAudio_UpdateReceiving(base.InnerHandle, ref updateReceivingOptionsInternal, zero, onUpdateReceivingCallbackInternal);
			Helper.Dispose<UpdateReceivingOptionsInternal>(ref updateReceivingOptionsInternal);
		}

		public void UpdateReceivingVolume(ref UpdateReceivingVolumeOptions options, object clientData, OnUpdateReceivingVolumeCallback completionDelegate)
		{
			UpdateReceivingVolumeOptionsInternal updateReceivingVolumeOptionsInternal = default(UpdateReceivingVolumeOptionsInternal);
			updateReceivingVolumeOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnUpdateReceivingVolumeCallbackInternal onUpdateReceivingVolumeCallbackInternal = new OnUpdateReceivingVolumeCallbackInternal(RTCAudioInterface.OnUpdateReceivingVolumeCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onUpdateReceivingVolumeCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_RTCAudio_UpdateReceivingVolume(base.InnerHandle, ref updateReceivingVolumeOptionsInternal, zero, onUpdateReceivingVolumeCallbackInternal);
			Helper.Dispose<UpdateReceivingVolumeOptionsInternal>(ref updateReceivingVolumeOptionsInternal);
		}

		public void UpdateSending(ref UpdateSendingOptions options, object clientData, OnUpdateSendingCallback completionDelegate)
		{
			UpdateSendingOptionsInternal updateSendingOptionsInternal = default(UpdateSendingOptionsInternal);
			updateSendingOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnUpdateSendingCallbackInternal onUpdateSendingCallbackInternal = new OnUpdateSendingCallbackInternal(RTCAudioInterface.OnUpdateSendingCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onUpdateSendingCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_RTCAudio_UpdateSending(base.InnerHandle, ref updateSendingOptionsInternal, zero, onUpdateSendingCallbackInternal);
			Helper.Dispose<UpdateSendingOptionsInternal>(ref updateSendingOptionsInternal);
		}

		public void UpdateSendingVolume(ref UpdateSendingVolumeOptions options, object clientData, OnUpdateSendingVolumeCallback completionDelegate)
		{
			UpdateSendingVolumeOptionsInternal updateSendingVolumeOptionsInternal = default(UpdateSendingVolumeOptionsInternal);
			updateSendingVolumeOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnUpdateSendingVolumeCallbackInternal onUpdateSendingVolumeCallbackInternal = new OnUpdateSendingVolumeCallbackInternal(RTCAudioInterface.OnUpdateSendingVolumeCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onUpdateSendingVolumeCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_RTCAudio_UpdateSendingVolume(base.InnerHandle, ref updateSendingVolumeOptionsInternal, zero, onUpdateSendingVolumeCallbackInternal);
			Helper.Dispose<UpdateSendingVolumeOptionsInternal>(ref updateSendingVolumeOptionsInternal);
		}

		[MonoPInvokeCallback(typeof(OnAudioBeforeRenderCallbackInternal))]
		internal static void OnAudioBeforeRenderCallbackInternalImplementation(ref AudioBeforeRenderCallbackInfoInternal data)
		{
			OnAudioBeforeRenderCallback onAudioBeforeRenderCallback;
			AudioBeforeRenderCallbackInfo audioBeforeRenderCallbackInfo;
			if (Helper.TryGetCallback<AudioBeforeRenderCallbackInfoInternal, OnAudioBeforeRenderCallback, AudioBeforeRenderCallbackInfo>(ref data, out onAudioBeforeRenderCallback, out audioBeforeRenderCallbackInfo))
			{
				onAudioBeforeRenderCallback(ref audioBeforeRenderCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnAudioBeforeSendCallbackInternal))]
		internal static void OnAudioBeforeSendCallbackInternalImplementation(ref AudioBeforeSendCallbackInfoInternal data)
		{
			OnAudioBeforeSendCallback onAudioBeforeSendCallback;
			AudioBeforeSendCallbackInfo audioBeforeSendCallbackInfo;
			if (Helper.TryGetCallback<AudioBeforeSendCallbackInfoInternal, OnAudioBeforeSendCallback, AudioBeforeSendCallbackInfo>(ref data, out onAudioBeforeSendCallback, out audioBeforeSendCallbackInfo))
			{
				onAudioBeforeSendCallback(ref audioBeforeSendCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnAudioDevicesChangedCallbackInternal))]
		internal static void OnAudioDevicesChangedCallbackInternalImplementation(ref AudioDevicesChangedCallbackInfoInternal data)
		{
			OnAudioDevicesChangedCallback onAudioDevicesChangedCallback;
			AudioDevicesChangedCallbackInfo audioDevicesChangedCallbackInfo;
			if (Helper.TryGetCallback<AudioDevicesChangedCallbackInfoInternal, OnAudioDevicesChangedCallback, AudioDevicesChangedCallbackInfo>(ref data, out onAudioDevicesChangedCallback, out audioDevicesChangedCallbackInfo))
			{
				onAudioDevicesChangedCallback(ref audioDevicesChangedCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnAudioInputStateCallbackInternal))]
		internal static void OnAudioInputStateCallbackInternalImplementation(ref AudioInputStateCallbackInfoInternal data)
		{
			OnAudioInputStateCallback onAudioInputStateCallback;
			AudioInputStateCallbackInfo audioInputStateCallbackInfo;
			if (Helper.TryGetCallback<AudioInputStateCallbackInfoInternal, OnAudioInputStateCallback, AudioInputStateCallbackInfo>(ref data, out onAudioInputStateCallback, out audioInputStateCallbackInfo))
			{
				onAudioInputStateCallback(ref audioInputStateCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnAudioOutputStateCallbackInternal))]
		internal static void OnAudioOutputStateCallbackInternalImplementation(ref AudioOutputStateCallbackInfoInternal data)
		{
			OnAudioOutputStateCallback onAudioOutputStateCallback;
			AudioOutputStateCallbackInfo audioOutputStateCallbackInfo;
			if (Helper.TryGetCallback<AudioOutputStateCallbackInfoInternal, OnAudioOutputStateCallback, AudioOutputStateCallbackInfo>(ref data, out onAudioOutputStateCallback, out audioOutputStateCallbackInfo))
			{
				onAudioOutputStateCallback(ref audioOutputStateCallbackInfo);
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

		[MonoPInvokeCallback(typeof(OnQueryInputDevicesInformationCallbackInternal))]
		internal static void OnQueryInputDevicesInformationCallbackInternalImplementation(ref OnQueryInputDevicesInformationCallbackInfoInternal data)
		{
			OnQueryInputDevicesInformationCallback onQueryInputDevicesInformationCallback;
			OnQueryInputDevicesInformationCallbackInfo onQueryInputDevicesInformationCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<OnQueryInputDevicesInformationCallbackInfoInternal, OnQueryInputDevicesInformationCallback, OnQueryInputDevicesInformationCallbackInfo>(ref data, out onQueryInputDevicesInformationCallback, out onQueryInputDevicesInformationCallbackInfo))
			{
				onQueryInputDevicesInformationCallback(ref onQueryInputDevicesInformationCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnQueryOutputDevicesInformationCallbackInternal))]
		internal static void OnQueryOutputDevicesInformationCallbackInternalImplementation(ref OnQueryOutputDevicesInformationCallbackInfoInternal data)
		{
			OnQueryOutputDevicesInformationCallback onQueryOutputDevicesInformationCallback;
			OnQueryOutputDevicesInformationCallbackInfo onQueryOutputDevicesInformationCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<OnQueryOutputDevicesInformationCallbackInfoInternal, OnQueryOutputDevicesInformationCallback, OnQueryOutputDevicesInformationCallbackInfo>(ref data, out onQueryOutputDevicesInformationCallback, out onQueryOutputDevicesInformationCallbackInfo))
			{
				onQueryOutputDevicesInformationCallback(ref onQueryOutputDevicesInformationCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnRegisterPlatformUserCallbackInternal))]
		internal static void OnRegisterPlatformUserCallbackInternalImplementation(ref OnRegisterPlatformUserCallbackInfoInternal data)
		{
			OnRegisterPlatformUserCallback onRegisterPlatformUserCallback;
			OnRegisterPlatformUserCallbackInfo onRegisterPlatformUserCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<OnRegisterPlatformUserCallbackInfoInternal, OnRegisterPlatformUserCallback, OnRegisterPlatformUserCallbackInfo>(ref data, out onRegisterPlatformUserCallback, out onRegisterPlatformUserCallbackInfo))
			{
				onRegisterPlatformUserCallback(ref onRegisterPlatformUserCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnSetInputDeviceSettingsCallbackInternal))]
		internal static void OnSetInputDeviceSettingsCallbackInternalImplementation(ref OnSetInputDeviceSettingsCallbackInfoInternal data)
		{
			OnSetInputDeviceSettingsCallback onSetInputDeviceSettingsCallback;
			OnSetInputDeviceSettingsCallbackInfo onSetInputDeviceSettingsCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<OnSetInputDeviceSettingsCallbackInfoInternal, OnSetInputDeviceSettingsCallback, OnSetInputDeviceSettingsCallbackInfo>(ref data, out onSetInputDeviceSettingsCallback, out onSetInputDeviceSettingsCallbackInfo))
			{
				onSetInputDeviceSettingsCallback(ref onSetInputDeviceSettingsCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnSetOutputDeviceSettingsCallbackInternal))]
		internal static void OnSetOutputDeviceSettingsCallbackInternalImplementation(ref OnSetOutputDeviceSettingsCallbackInfoInternal data)
		{
			OnSetOutputDeviceSettingsCallback onSetOutputDeviceSettingsCallback;
			OnSetOutputDeviceSettingsCallbackInfo onSetOutputDeviceSettingsCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<OnSetOutputDeviceSettingsCallbackInfoInternal, OnSetOutputDeviceSettingsCallback, OnSetOutputDeviceSettingsCallbackInfo>(ref data, out onSetOutputDeviceSettingsCallback, out onSetOutputDeviceSettingsCallbackInfo))
			{
				onSetOutputDeviceSettingsCallback(ref onSetOutputDeviceSettingsCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnUnregisterPlatformUserCallbackInternal))]
		internal static void OnUnregisterPlatformUserCallbackInternalImplementation(ref OnUnregisterPlatformUserCallbackInfoInternal data)
		{
			OnUnregisterPlatformUserCallback onUnregisterPlatformUserCallback;
			OnUnregisterPlatformUserCallbackInfo onUnregisterPlatformUserCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<OnUnregisterPlatformUserCallbackInfoInternal, OnUnregisterPlatformUserCallback, OnUnregisterPlatformUserCallbackInfo>(ref data, out onUnregisterPlatformUserCallback, out onUnregisterPlatformUserCallbackInfo))
			{
				onUnregisterPlatformUserCallback(ref onUnregisterPlatformUserCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnUpdateParticipantVolumeCallbackInternal))]
		internal static void OnUpdateParticipantVolumeCallbackInternalImplementation(ref UpdateParticipantVolumeCallbackInfoInternal data)
		{
			OnUpdateParticipantVolumeCallback onUpdateParticipantVolumeCallback;
			UpdateParticipantVolumeCallbackInfo updateParticipantVolumeCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<UpdateParticipantVolumeCallbackInfoInternal, OnUpdateParticipantVolumeCallback, UpdateParticipantVolumeCallbackInfo>(ref data, out onUpdateParticipantVolumeCallback, out updateParticipantVolumeCallbackInfo))
			{
				onUpdateParticipantVolumeCallback(ref updateParticipantVolumeCallbackInfo);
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

		[MonoPInvokeCallback(typeof(OnUpdateReceivingVolumeCallbackInternal))]
		internal static void OnUpdateReceivingVolumeCallbackInternalImplementation(ref UpdateReceivingVolumeCallbackInfoInternal data)
		{
			OnUpdateReceivingVolumeCallback onUpdateReceivingVolumeCallback;
			UpdateReceivingVolumeCallbackInfo updateReceivingVolumeCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<UpdateReceivingVolumeCallbackInfoInternal, OnUpdateReceivingVolumeCallback, UpdateReceivingVolumeCallbackInfo>(ref data, out onUpdateReceivingVolumeCallback, out updateReceivingVolumeCallbackInfo))
			{
				onUpdateReceivingVolumeCallback(ref updateReceivingVolumeCallbackInfo);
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

		[MonoPInvokeCallback(typeof(OnUpdateSendingVolumeCallbackInternal))]
		internal static void OnUpdateSendingVolumeCallbackInternalImplementation(ref UpdateSendingVolumeCallbackInfoInternal data)
		{
			OnUpdateSendingVolumeCallback onUpdateSendingVolumeCallback;
			UpdateSendingVolumeCallbackInfo updateSendingVolumeCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<UpdateSendingVolumeCallbackInfoInternal, OnUpdateSendingVolumeCallback, UpdateSendingVolumeCallbackInfo>(ref data, out onUpdateSendingVolumeCallback, out updateSendingVolumeCallbackInfo))
			{
				onUpdateSendingVolumeCallback(ref updateSendingVolumeCallbackInfo);
			}
		}
	}
}
