using System;
using Epic.OnlineServices.AntiCheatCommon;

namespace Epic.OnlineServices.AntiCheatServer
{
	public sealed class AntiCheatServerInterface : Handle
	{
		public const int AddnotifyclientactionrequiredApiLatest = 1;

		public const int AddnotifyclientauthstatuschangedApiLatest = 1;

		public const int AddnotifymessagetoclientApiLatest = 1;

		public const int BeginsessionApiLatest = 3;

		public const int BeginsessionMaxRegistertimeout = 120;

		public const int BeginsessionMinRegistertimeout = 10;

		public const int EndsessionApiLatest = 1;

		public const int GetprotectmessageoutputlengthApiLatest = 1;

		public const int OnmessagetoclientcallbackMaxMessageSize = 512;

		public const int ProtectmessageApiLatest = 1;

		public const int ReceivemessagefromclientApiLatest = 1;

		public const int RegisterclientApiLatest = 3;

		public const int SetclientnetworkstateApiLatest = 1;

		public const int UnprotectmessageApiLatest = 1;

		public const int UnregisterclientApiLatest = 1;

		public AntiCheatServerInterface()
		{
		}

		public AntiCheatServerInterface(IntPtr innerHandle)
			: base(innerHandle)
		{
		}

		public ulong AddNotifyClientActionRequired(ref AddNotifyClientActionRequiredOptions options, object clientData, OnClientActionRequiredCallback notificationFn)
		{
			AddNotifyClientActionRequiredOptionsInternal addNotifyClientActionRequiredOptionsInternal = default(AddNotifyClientActionRequiredOptionsInternal);
			addNotifyClientActionRequiredOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnClientActionRequiredCallbackInternal onClientActionRequiredCallbackInternal = new OnClientActionRequiredCallbackInternal(AntiCheatServerInterface.OnClientActionRequiredCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, notificationFn, onClientActionRequiredCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_AntiCheatServer_AddNotifyClientActionRequired(base.InnerHandle, ref addNotifyClientActionRequiredOptionsInternal, zero, onClientActionRequiredCallbackInternal);
			Helper.Dispose<AddNotifyClientActionRequiredOptionsInternal>(ref addNotifyClientActionRequiredOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public ulong AddNotifyClientAuthStatusChanged(ref AddNotifyClientAuthStatusChangedOptions options, object clientData, OnClientAuthStatusChangedCallback notificationFn)
		{
			AddNotifyClientAuthStatusChangedOptionsInternal addNotifyClientAuthStatusChangedOptionsInternal = default(AddNotifyClientAuthStatusChangedOptionsInternal);
			addNotifyClientAuthStatusChangedOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnClientAuthStatusChangedCallbackInternal onClientAuthStatusChangedCallbackInternal = new OnClientAuthStatusChangedCallbackInternal(AntiCheatServerInterface.OnClientAuthStatusChangedCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, notificationFn, onClientAuthStatusChangedCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_AntiCheatServer_AddNotifyClientAuthStatusChanged(base.InnerHandle, ref addNotifyClientAuthStatusChangedOptionsInternal, zero, onClientAuthStatusChangedCallbackInternal);
			Helper.Dispose<AddNotifyClientAuthStatusChangedOptionsInternal>(ref addNotifyClientAuthStatusChangedOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public ulong AddNotifyMessageToClient(ref AddNotifyMessageToClientOptions options, object clientData, OnMessageToClientCallback notificationFn)
		{
			AddNotifyMessageToClientOptionsInternal addNotifyMessageToClientOptionsInternal = default(AddNotifyMessageToClientOptionsInternal);
			addNotifyMessageToClientOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnMessageToClientCallbackInternal onMessageToClientCallbackInternal = new OnMessageToClientCallbackInternal(AntiCheatServerInterface.OnMessageToClientCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, notificationFn, onMessageToClientCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_AntiCheatServer_AddNotifyMessageToClient(base.InnerHandle, ref addNotifyMessageToClientOptionsInternal, zero, onMessageToClientCallbackInternal);
			Helper.Dispose<AddNotifyMessageToClientOptionsInternal>(ref addNotifyMessageToClientOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public Result BeginSession(ref BeginSessionOptions options)
		{
			BeginSessionOptionsInternal beginSessionOptionsInternal = default(BeginSessionOptionsInternal);
			beginSessionOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_AntiCheatServer_BeginSession(base.InnerHandle, ref beginSessionOptionsInternal);
			Helper.Dispose<BeginSessionOptionsInternal>(ref beginSessionOptionsInternal);
			return result;
		}

		public Result EndSession(ref EndSessionOptions options)
		{
			EndSessionOptionsInternal endSessionOptionsInternal = default(EndSessionOptionsInternal);
			endSessionOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_AntiCheatServer_EndSession(base.InnerHandle, ref endSessionOptionsInternal);
			Helper.Dispose<EndSessionOptionsInternal>(ref endSessionOptionsInternal);
			return result;
		}

		public Result GetProtectMessageOutputLength(ref GetProtectMessageOutputLengthOptions options, out uint outBufferSizeBytes)
		{
			GetProtectMessageOutputLengthOptionsInternal getProtectMessageOutputLengthOptionsInternal = default(GetProtectMessageOutputLengthOptionsInternal);
			getProtectMessageOutputLengthOptionsInternal.Set(ref options);
			outBufferSizeBytes = Helper.GetDefault<uint>();
			Result result = Bindings.EOS_AntiCheatServer_GetProtectMessageOutputLength(base.InnerHandle, ref getProtectMessageOutputLengthOptionsInternal, ref outBufferSizeBytes);
			Helper.Dispose<GetProtectMessageOutputLengthOptionsInternal>(ref getProtectMessageOutputLengthOptionsInternal);
			return result;
		}

		public Result LogEvent(ref LogEventOptions options)
		{
			LogEventOptionsInternal logEventOptionsInternal = default(LogEventOptionsInternal);
			logEventOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_AntiCheatServer_LogEvent(base.InnerHandle, ref logEventOptionsInternal);
			Helper.Dispose<LogEventOptionsInternal>(ref logEventOptionsInternal);
			return result;
		}

		public Result LogGameRoundEnd(ref LogGameRoundEndOptions options)
		{
			LogGameRoundEndOptionsInternal logGameRoundEndOptionsInternal = default(LogGameRoundEndOptionsInternal);
			logGameRoundEndOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_AntiCheatServer_LogGameRoundEnd(base.InnerHandle, ref logGameRoundEndOptionsInternal);
			Helper.Dispose<LogGameRoundEndOptionsInternal>(ref logGameRoundEndOptionsInternal);
			return result;
		}

		public Result LogGameRoundStart(ref LogGameRoundStartOptions options)
		{
			LogGameRoundStartOptionsInternal logGameRoundStartOptionsInternal = default(LogGameRoundStartOptionsInternal);
			logGameRoundStartOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_AntiCheatServer_LogGameRoundStart(base.InnerHandle, ref logGameRoundStartOptionsInternal);
			Helper.Dispose<LogGameRoundStartOptionsInternal>(ref logGameRoundStartOptionsInternal);
			return result;
		}

		public Result LogPlayerDespawn(ref LogPlayerDespawnOptions options)
		{
			LogPlayerDespawnOptionsInternal logPlayerDespawnOptionsInternal = default(LogPlayerDespawnOptionsInternal);
			logPlayerDespawnOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_AntiCheatServer_LogPlayerDespawn(base.InnerHandle, ref logPlayerDespawnOptionsInternal);
			Helper.Dispose<LogPlayerDespawnOptionsInternal>(ref logPlayerDespawnOptionsInternal);
			return result;
		}

		public Result LogPlayerRevive(ref LogPlayerReviveOptions options)
		{
			LogPlayerReviveOptionsInternal logPlayerReviveOptionsInternal = default(LogPlayerReviveOptionsInternal);
			logPlayerReviveOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_AntiCheatServer_LogPlayerRevive(base.InnerHandle, ref logPlayerReviveOptionsInternal);
			Helper.Dispose<LogPlayerReviveOptionsInternal>(ref logPlayerReviveOptionsInternal);
			return result;
		}

		public Result LogPlayerSpawn(ref LogPlayerSpawnOptions options)
		{
			LogPlayerSpawnOptionsInternal logPlayerSpawnOptionsInternal = default(LogPlayerSpawnOptionsInternal);
			logPlayerSpawnOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_AntiCheatServer_LogPlayerSpawn(base.InnerHandle, ref logPlayerSpawnOptionsInternal);
			Helper.Dispose<LogPlayerSpawnOptionsInternal>(ref logPlayerSpawnOptionsInternal);
			return result;
		}

		public Result LogPlayerTakeDamage(ref LogPlayerTakeDamageOptions options)
		{
			LogPlayerTakeDamageOptionsInternal logPlayerTakeDamageOptionsInternal = default(LogPlayerTakeDamageOptionsInternal);
			logPlayerTakeDamageOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_AntiCheatServer_LogPlayerTakeDamage(base.InnerHandle, ref logPlayerTakeDamageOptionsInternal);
			Helper.Dispose<LogPlayerTakeDamageOptionsInternal>(ref logPlayerTakeDamageOptionsInternal);
			return result;
		}

		public Result LogPlayerTick(ref LogPlayerTickOptions options)
		{
			LogPlayerTickOptionsInternal logPlayerTickOptionsInternal = default(LogPlayerTickOptionsInternal);
			logPlayerTickOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_AntiCheatServer_LogPlayerTick(base.InnerHandle, ref logPlayerTickOptionsInternal);
			Helper.Dispose<LogPlayerTickOptionsInternal>(ref logPlayerTickOptionsInternal);
			return result;
		}

		public Result LogPlayerUseAbility(ref LogPlayerUseAbilityOptions options)
		{
			LogPlayerUseAbilityOptionsInternal logPlayerUseAbilityOptionsInternal = default(LogPlayerUseAbilityOptionsInternal);
			logPlayerUseAbilityOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_AntiCheatServer_LogPlayerUseAbility(base.InnerHandle, ref logPlayerUseAbilityOptionsInternal);
			Helper.Dispose<LogPlayerUseAbilityOptionsInternal>(ref logPlayerUseAbilityOptionsInternal);
			return result;
		}

		public Result LogPlayerUseWeapon(ref LogPlayerUseWeaponOptions options)
		{
			LogPlayerUseWeaponOptionsInternal logPlayerUseWeaponOptionsInternal = default(LogPlayerUseWeaponOptionsInternal);
			logPlayerUseWeaponOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_AntiCheatServer_LogPlayerUseWeapon(base.InnerHandle, ref logPlayerUseWeaponOptionsInternal);
			Helper.Dispose<LogPlayerUseWeaponOptionsInternal>(ref logPlayerUseWeaponOptionsInternal);
			return result;
		}

		public Result ProtectMessage(ref ProtectMessageOptions options, ArraySegment<byte> outBuffer, out uint outBytesWritten)
		{
			ProtectMessageOptionsInternal protectMessageOptionsInternal = default(ProtectMessageOptionsInternal);
			protectMessageOptionsInternal.Set(ref options);
			outBytesWritten = 0U;
			IntPtr intPtr = Helper.AddPinnedBuffer(outBuffer);
			Result result = Bindings.EOS_AntiCheatServer_ProtectMessage(base.InnerHandle, ref protectMessageOptionsInternal, intPtr, ref outBytesWritten);
			Helper.Dispose<ProtectMessageOptionsInternal>(ref protectMessageOptionsInternal);
			Helper.Dispose(ref intPtr);
			return result;
		}

		public Result ReceiveMessageFromClient(ref ReceiveMessageFromClientOptions options)
		{
			ReceiveMessageFromClientOptionsInternal receiveMessageFromClientOptionsInternal = default(ReceiveMessageFromClientOptionsInternal);
			receiveMessageFromClientOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_AntiCheatServer_ReceiveMessageFromClient(base.InnerHandle, ref receiveMessageFromClientOptionsInternal);
			Helper.Dispose<ReceiveMessageFromClientOptionsInternal>(ref receiveMessageFromClientOptionsInternal);
			return result;
		}

		public Result RegisterClient(ref RegisterClientOptions options)
		{
			RegisterClientOptionsInternal registerClientOptionsInternal = default(RegisterClientOptionsInternal);
			registerClientOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_AntiCheatServer_RegisterClient(base.InnerHandle, ref registerClientOptionsInternal);
			Helper.Dispose<RegisterClientOptionsInternal>(ref registerClientOptionsInternal);
			return result;
		}

		public Result RegisterEvent(ref RegisterEventOptions options)
		{
			RegisterEventOptionsInternal registerEventOptionsInternal = default(RegisterEventOptionsInternal);
			registerEventOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_AntiCheatServer_RegisterEvent(base.InnerHandle, ref registerEventOptionsInternal);
			Helper.Dispose<RegisterEventOptionsInternal>(ref registerEventOptionsInternal);
			return result;
		}

		public void RemoveNotifyClientActionRequired(ulong notificationId)
		{
			Bindings.EOS_AntiCheatServer_RemoveNotifyClientActionRequired(base.InnerHandle, notificationId);
			Helper.RemoveCallbackByNotificationId(notificationId);
		}

		public void RemoveNotifyClientAuthStatusChanged(ulong notificationId)
		{
			Bindings.EOS_AntiCheatServer_RemoveNotifyClientAuthStatusChanged(base.InnerHandle, notificationId);
			Helper.RemoveCallbackByNotificationId(notificationId);
		}

		public void RemoveNotifyMessageToClient(ulong notificationId)
		{
			Bindings.EOS_AntiCheatServer_RemoveNotifyMessageToClient(base.InnerHandle, notificationId);
			Helper.RemoveCallbackByNotificationId(notificationId);
		}

		public Result SetClientDetails(ref SetClientDetailsOptions options)
		{
			SetClientDetailsOptionsInternal setClientDetailsOptionsInternal = default(SetClientDetailsOptionsInternal);
			setClientDetailsOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_AntiCheatServer_SetClientDetails(base.InnerHandle, ref setClientDetailsOptionsInternal);
			Helper.Dispose<SetClientDetailsOptionsInternal>(ref setClientDetailsOptionsInternal);
			return result;
		}

		public Result SetClientNetworkState(ref SetClientNetworkStateOptions options)
		{
			SetClientNetworkStateOptionsInternal setClientNetworkStateOptionsInternal = default(SetClientNetworkStateOptionsInternal);
			setClientNetworkStateOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_AntiCheatServer_SetClientNetworkState(base.InnerHandle, ref setClientNetworkStateOptionsInternal);
			Helper.Dispose<SetClientNetworkStateOptionsInternal>(ref setClientNetworkStateOptionsInternal);
			return result;
		}

		public Result SetGameSessionId(ref SetGameSessionIdOptions options)
		{
			SetGameSessionIdOptionsInternal setGameSessionIdOptionsInternal = default(SetGameSessionIdOptionsInternal);
			setGameSessionIdOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_AntiCheatServer_SetGameSessionId(base.InnerHandle, ref setGameSessionIdOptionsInternal);
			Helper.Dispose<SetGameSessionIdOptionsInternal>(ref setGameSessionIdOptionsInternal);
			return result;
		}

		public Result UnprotectMessage(ref UnprotectMessageOptions options, ArraySegment<byte> outBuffer, out uint outBytesWritten)
		{
			UnprotectMessageOptionsInternal unprotectMessageOptionsInternal = default(UnprotectMessageOptionsInternal);
			unprotectMessageOptionsInternal.Set(ref options);
			outBytesWritten = 0U;
			IntPtr intPtr = Helper.AddPinnedBuffer(outBuffer);
			Result result = Bindings.EOS_AntiCheatServer_UnprotectMessage(base.InnerHandle, ref unprotectMessageOptionsInternal, intPtr, ref outBytesWritten);
			Helper.Dispose<UnprotectMessageOptionsInternal>(ref unprotectMessageOptionsInternal);
			Helper.Dispose(ref intPtr);
			return result;
		}

		public Result UnregisterClient(ref UnregisterClientOptions options)
		{
			UnregisterClientOptionsInternal unregisterClientOptionsInternal = default(UnregisterClientOptionsInternal);
			unregisterClientOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_AntiCheatServer_UnregisterClient(base.InnerHandle, ref unregisterClientOptionsInternal);
			Helper.Dispose<UnregisterClientOptionsInternal>(ref unregisterClientOptionsInternal);
			return result;
		}

		[MonoPInvokeCallback(typeof(OnClientActionRequiredCallbackInternal))]
		internal static void OnClientActionRequiredCallbackInternalImplementation(ref OnClientActionRequiredCallbackInfoInternal data)
		{
			OnClientActionRequiredCallback onClientActionRequiredCallback;
			OnClientActionRequiredCallbackInfo onClientActionRequiredCallbackInfo;
			if (Helper.TryGetCallback<OnClientActionRequiredCallbackInfoInternal, OnClientActionRequiredCallback, OnClientActionRequiredCallbackInfo>(ref data, out onClientActionRequiredCallback, out onClientActionRequiredCallbackInfo))
			{
				onClientActionRequiredCallback(ref onClientActionRequiredCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnClientAuthStatusChangedCallbackInternal))]
		internal static void OnClientAuthStatusChangedCallbackInternalImplementation(ref OnClientAuthStatusChangedCallbackInfoInternal data)
		{
			OnClientAuthStatusChangedCallback onClientAuthStatusChangedCallback;
			OnClientAuthStatusChangedCallbackInfo onClientAuthStatusChangedCallbackInfo;
			if (Helper.TryGetCallback<OnClientAuthStatusChangedCallbackInfoInternal, OnClientAuthStatusChangedCallback, OnClientAuthStatusChangedCallbackInfo>(ref data, out onClientAuthStatusChangedCallback, out onClientAuthStatusChangedCallbackInfo))
			{
				onClientAuthStatusChangedCallback(ref onClientAuthStatusChangedCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnMessageToClientCallbackInternal))]
		internal static void OnMessageToClientCallbackInternalImplementation(ref OnMessageToClientCallbackInfoInternal data)
		{
			OnMessageToClientCallback onMessageToClientCallback;
			OnMessageToClientCallbackInfo onMessageToClientCallbackInfo;
			if (Helper.TryGetCallback<OnMessageToClientCallbackInfoInternal, OnMessageToClientCallback, OnMessageToClientCallbackInfo>(ref data, out onMessageToClientCallback, out onMessageToClientCallbackInfo))
			{
				onMessageToClientCallback(ref onMessageToClientCallbackInfo);
			}
		}
	}
}
