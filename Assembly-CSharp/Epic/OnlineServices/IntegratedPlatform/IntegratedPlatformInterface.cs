using System;

namespace Epic.OnlineServices.IntegratedPlatform
{
	public sealed class IntegratedPlatformInterface : Handle
	{
		public const int AddnotifyuserloginstatuschangedApiLatest = 1;

		public const int ClearuserprelogoutcallbackApiLatest = 1;

		public const int CreateintegratedplatformoptionscontainerApiLatest = 1;

		public const int FinalizedeferreduserlogoutApiLatest = 1;

		public const int OptionsApiLatest = 1;

		public const int SetuserloginstatusApiLatest = 1;

		public const int SetuserprelogoutcallbackApiLatest = 1;

		public const int SteamMaxSteamapiinterfaceversionsarraySize = 4096;

		public const int SteamOptionsApiLatest = 3;

		public IntegratedPlatformInterface()
		{
		}

		public IntegratedPlatformInterface(IntPtr innerHandle)
			: base(innerHandle)
		{
		}

		public ulong AddNotifyUserLoginStatusChanged(ref AddNotifyUserLoginStatusChangedOptions options, object clientData, OnUserLoginStatusChangedCallback callbackFunction)
		{
			AddNotifyUserLoginStatusChangedOptionsInternal addNotifyUserLoginStatusChangedOptionsInternal = default(AddNotifyUserLoginStatusChangedOptionsInternal);
			addNotifyUserLoginStatusChangedOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnUserLoginStatusChangedCallbackInternal onUserLoginStatusChangedCallbackInternal = new OnUserLoginStatusChangedCallbackInternal(IntegratedPlatformInterface.OnUserLoginStatusChangedCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, callbackFunction, onUserLoginStatusChangedCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_IntegratedPlatform_AddNotifyUserLoginStatusChanged(base.InnerHandle, ref addNotifyUserLoginStatusChangedOptionsInternal, zero, onUserLoginStatusChangedCallbackInternal);
			Helper.Dispose<AddNotifyUserLoginStatusChangedOptionsInternal>(ref addNotifyUserLoginStatusChangedOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public void ClearUserPreLogoutCallback(ref ClearUserPreLogoutCallbackOptions options)
		{
			ClearUserPreLogoutCallbackOptionsInternal clearUserPreLogoutCallbackOptionsInternal = default(ClearUserPreLogoutCallbackOptionsInternal);
			clearUserPreLogoutCallbackOptionsInternal.Set(ref options);
			Bindings.EOS_IntegratedPlatform_ClearUserPreLogoutCallback(base.InnerHandle, ref clearUserPreLogoutCallbackOptionsInternal);
			Helper.Dispose<ClearUserPreLogoutCallbackOptionsInternal>(ref clearUserPreLogoutCallbackOptionsInternal);
		}

		public static Result CreateIntegratedPlatformOptionsContainer(ref CreateIntegratedPlatformOptionsContainerOptions options, out IntegratedPlatformOptionsContainer outIntegratedPlatformOptionsContainerHandle)
		{
			CreateIntegratedPlatformOptionsContainerOptionsInternal createIntegratedPlatformOptionsContainerOptionsInternal = default(CreateIntegratedPlatformOptionsContainerOptionsInternal);
			createIntegratedPlatformOptionsContainerOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_IntegratedPlatform_CreateIntegratedPlatformOptionsContainer(ref createIntegratedPlatformOptionsContainerOptionsInternal, ref zero);
			Helper.Dispose<CreateIntegratedPlatformOptionsContainerOptionsInternal>(ref createIntegratedPlatformOptionsContainerOptionsInternal);
			Helper.Get<IntegratedPlatformOptionsContainer>(zero, out outIntegratedPlatformOptionsContainerHandle);
			return result;
		}

		public Result FinalizeDeferredUserLogout(ref FinalizeDeferredUserLogoutOptions options)
		{
			FinalizeDeferredUserLogoutOptionsInternal finalizeDeferredUserLogoutOptionsInternal = default(FinalizeDeferredUserLogoutOptionsInternal);
			finalizeDeferredUserLogoutOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_IntegratedPlatform_FinalizeDeferredUserLogout(base.InnerHandle, ref finalizeDeferredUserLogoutOptionsInternal);
			Helper.Dispose<FinalizeDeferredUserLogoutOptionsInternal>(ref finalizeDeferredUserLogoutOptionsInternal);
			return result;
		}

		public void RemoveNotifyUserLoginStatusChanged(ulong notificationId)
		{
			Bindings.EOS_IntegratedPlatform_RemoveNotifyUserLoginStatusChanged(base.InnerHandle, notificationId);
			Helper.RemoveCallbackByNotificationId(notificationId);
		}

		public Result SetUserLoginStatus(ref SetUserLoginStatusOptions options)
		{
			SetUserLoginStatusOptionsInternal setUserLoginStatusOptionsInternal = default(SetUserLoginStatusOptionsInternal);
			setUserLoginStatusOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_IntegratedPlatform_SetUserLoginStatus(base.InnerHandle, ref setUserLoginStatusOptionsInternal);
			Helper.Dispose<SetUserLoginStatusOptionsInternal>(ref setUserLoginStatusOptionsInternal);
			return result;
		}

		public Result SetUserPreLogoutCallback(ref SetUserPreLogoutCallbackOptions options, object clientData, OnUserPreLogoutCallback callbackFunction)
		{
			SetUserPreLogoutCallbackOptionsInternal setUserPreLogoutCallbackOptionsInternal = default(SetUserPreLogoutCallbackOptionsInternal);
			setUserPreLogoutCallbackOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnUserPreLogoutCallbackInternal onUserPreLogoutCallbackInternal = new OnUserPreLogoutCallbackInternal(IntegratedPlatformInterface.OnUserPreLogoutCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, callbackFunction, onUserPreLogoutCallbackInternal, Array.Empty<Delegate>());
			Result result = Bindings.EOS_IntegratedPlatform_SetUserPreLogoutCallback(base.InnerHandle, ref setUserPreLogoutCallbackOptionsInternal, zero, onUserPreLogoutCallbackInternal);
			Helper.Dispose<SetUserPreLogoutCallbackOptionsInternal>(ref setUserPreLogoutCallbackOptionsInternal);
			return result;
		}

		[MonoPInvokeCallback(typeof(OnUserLoginStatusChangedCallbackInternal))]
		internal static void OnUserLoginStatusChangedCallbackInternalImplementation(ref UserLoginStatusChangedCallbackInfoInternal data)
		{
			OnUserLoginStatusChangedCallback onUserLoginStatusChangedCallback;
			UserLoginStatusChangedCallbackInfo userLoginStatusChangedCallbackInfo;
			if (Helper.TryGetCallback<UserLoginStatusChangedCallbackInfoInternal, OnUserLoginStatusChangedCallback, UserLoginStatusChangedCallbackInfo>(ref data, out onUserLoginStatusChangedCallback, out userLoginStatusChangedCallbackInfo))
			{
				onUserLoginStatusChangedCallback(ref userLoginStatusChangedCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnUserPreLogoutCallbackInternal))]
		internal static IntegratedPlatformPreLogoutAction OnUserPreLogoutCallbackInternalImplementation(ref UserPreLogoutCallbackInfoInternal data)
		{
			OnUserPreLogoutCallback onUserPreLogoutCallback;
			UserPreLogoutCallbackInfo userPreLogoutCallbackInfo;
			if (Helper.TryGetCallback<UserPreLogoutCallbackInfoInternal, OnUserPreLogoutCallback, UserPreLogoutCallbackInfo>(ref data, out onUserPreLogoutCallback, out userPreLogoutCallbackInfo))
			{
				return onUserPreLogoutCallback(ref userPreLogoutCallbackInfo);
			}
			return Helper.GetDefault<IntegratedPlatformPreLogoutAction>();
		}
	}
}
