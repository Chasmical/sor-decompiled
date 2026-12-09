using System;

namespace Epic.OnlineServices.KWS
{
	public sealed class KWSInterface : Handle
	{
		public const int AddnotifypermissionsupdatereceivedApiLatest = 1;

		public const int CopypermissionbyindexApiLatest = 1;

		public const int CreateuserApiLatest = 1;

		public const int GetpermissionbykeyApiLatest = 1;

		public const int GetpermissionscountApiLatest = 1;

		public const int MaxPermissionLength = 32;

		public const int MaxPermissions = 16;

		public const int PermissionstatusApiLatest = 1;

		public const int QueryagegateApiLatest = 1;

		public const int QuerypermissionsApiLatest = 1;

		public const int RequestpermissionsApiLatest = 1;

		public const int UpdateparentemailApiLatest = 1;

		public KWSInterface()
		{
		}

		public KWSInterface(IntPtr innerHandle)
			: base(innerHandle)
		{
		}

		public ulong AddNotifyPermissionsUpdateReceived(ref AddNotifyPermissionsUpdateReceivedOptions options, object clientData, OnPermissionsUpdateReceivedCallback notificationFn)
		{
			AddNotifyPermissionsUpdateReceivedOptionsInternal addNotifyPermissionsUpdateReceivedOptionsInternal = default(AddNotifyPermissionsUpdateReceivedOptionsInternal);
			addNotifyPermissionsUpdateReceivedOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnPermissionsUpdateReceivedCallbackInternal onPermissionsUpdateReceivedCallbackInternal = new OnPermissionsUpdateReceivedCallbackInternal(KWSInterface.OnPermissionsUpdateReceivedCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, notificationFn, onPermissionsUpdateReceivedCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_KWS_AddNotifyPermissionsUpdateReceived(base.InnerHandle, ref addNotifyPermissionsUpdateReceivedOptionsInternal, zero, onPermissionsUpdateReceivedCallbackInternal);
			Helper.Dispose<AddNotifyPermissionsUpdateReceivedOptionsInternal>(ref addNotifyPermissionsUpdateReceivedOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public Result CopyPermissionByIndex(ref CopyPermissionByIndexOptions options, out PermissionStatus? outPermission)
		{
			CopyPermissionByIndexOptionsInternal copyPermissionByIndexOptionsInternal = default(CopyPermissionByIndexOptionsInternal);
			copyPermissionByIndexOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_KWS_CopyPermissionByIndex(base.InnerHandle, ref copyPermissionByIndexOptionsInternal, ref zero);
			Helper.Dispose<CopyPermissionByIndexOptionsInternal>(ref copyPermissionByIndexOptionsInternal);
			Helper.Get<PermissionStatusInternal, PermissionStatus>(zero, out outPermission);
			if (outPermission != null)
			{
				Bindings.EOS_KWS_PermissionStatus_Release(zero);
			}
			return result;
		}

		public void CreateUser(ref CreateUserOptions options, object clientData, OnCreateUserCallback completionDelegate)
		{
			CreateUserOptionsInternal createUserOptionsInternal = default(CreateUserOptionsInternal);
			createUserOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnCreateUserCallbackInternal onCreateUserCallbackInternal = new OnCreateUserCallbackInternal(KWSInterface.OnCreateUserCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onCreateUserCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_KWS_CreateUser(base.InnerHandle, ref createUserOptionsInternal, zero, onCreateUserCallbackInternal);
			Helper.Dispose<CreateUserOptionsInternal>(ref createUserOptionsInternal);
		}

		public Result GetPermissionByKey(ref GetPermissionByKeyOptions options, out KWSPermissionStatus outPermission)
		{
			GetPermissionByKeyOptionsInternal getPermissionByKeyOptionsInternal = default(GetPermissionByKeyOptionsInternal);
			getPermissionByKeyOptionsInternal.Set(ref options);
			outPermission = Helper.GetDefault<KWSPermissionStatus>();
			Result result = Bindings.EOS_KWS_GetPermissionByKey(base.InnerHandle, ref getPermissionByKeyOptionsInternal, ref outPermission);
			Helper.Dispose<GetPermissionByKeyOptionsInternal>(ref getPermissionByKeyOptionsInternal);
			return result;
		}

		public int GetPermissionsCount(ref GetPermissionsCountOptions options)
		{
			GetPermissionsCountOptionsInternal getPermissionsCountOptionsInternal = default(GetPermissionsCountOptionsInternal);
			getPermissionsCountOptionsInternal.Set(ref options);
			int num = Bindings.EOS_KWS_GetPermissionsCount(base.InnerHandle, ref getPermissionsCountOptionsInternal);
			Helper.Dispose<GetPermissionsCountOptionsInternal>(ref getPermissionsCountOptionsInternal);
			return num;
		}

		public void QueryAgeGate(ref QueryAgeGateOptions options, object clientData, OnQueryAgeGateCallback completionDelegate)
		{
			QueryAgeGateOptionsInternal queryAgeGateOptionsInternal = default(QueryAgeGateOptionsInternal);
			queryAgeGateOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnQueryAgeGateCallbackInternal onQueryAgeGateCallbackInternal = new OnQueryAgeGateCallbackInternal(KWSInterface.OnQueryAgeGateCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onQueryAgeGateCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_KWS_QueryAgeGate(base.InnerHandle, ref queryAgeGateOptionsInternal, zero, onQueryAgeGateCallbackInternal);
			Helper.Dispose<QueryAgeGateOptionsInternal>(ref queryAgeGateOptionsInternal);
		}

		public void QueryPermissions(ref QueryPermissionsOptions options, object clientData, OnQueryPermissionsCallback completionDelegate)
		{
			QueryPermissionsOptionsInternal queryPermissionsOptionsInternal = default(QueryPermissionsOptionsInternal);
			queryPermissionsOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnQueryPermissionsCallbackInternal onQueryPermissionsCallbackInternal = new OnQueryPermissionsCallbackInternal(KWSInterface.OnQueryPermissionsCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onQueryPermissionsCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_KWS_QueryPermissions(base.InnerHandle, ref queryPermissionsOptionsInternal, zero, onQueryPermissionsCallbackInternal);
			Helper.Dispose<QueryPermissionsOptionsInternal>(ref queryPermissionsOptionsInternal);
		}

		public void RemoveNotifyPermissionsUpdateReceived(ulong inId)
		{
			Bindings.EOS_KWS_RemoveNotifyPermissionsUpdateReceived(base.InnerHandle, inId);
			Helper.RemoveCallbackByNotificationId(inId);
		}

		public void RequestPermissions(ref RequestPermissionsOptions options, object clientData, OnRequestPermissionsCallback completionDelegate)
		{
			RequestPermissionsOptionsInternal requestPermissionsOptionsInternal = default(RequestPermissionsOptionsInternal);
			requestPermissionsOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnRequestPermissionsCallbackInternal onRequestPermissionsCallbackInternal = new OnRequestPermissionsCallbackInternal(KWSInterface.OnRequestPermissionsCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onRequestPermissionsCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_KWS_RequestPermissions(base.InnerHandle, ref requestPermissionsOptionsInternal, zero, onRequestPermissionsCallbackInternal);
			Helper.Dispose<RequestPermissionsOptionsInternal>(ref requestPermissionsOptionsInternal);
		}

		public void UpdateParentEmail(ref UpdateParentEmailOptions options, object clientData, OnUpdateParentEmailCallback completionDelegate)
		{
			UpdateParentEmailOptionsInternal updateParentEmailOptionsInternal = default(UpdateParentEmailOptionsInternal);
			updateParentEmailOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnUpdateParentEmailCallbackInternal onUpdateParentEmailCallbackInternal = new OnUpdateParentEmailCallbackInternal(KWSInterface.OnUpdateParentEmailCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onUpdateParentEmailCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_KWS_UpdateParentEmail(base.InnerHandle, ref updateParentEmailOptionsInternal, zero, onUpdateParentEmailCallbackInternal);
			Helper.Dispose<UpdateParentEmailOptionsInternal>(ref updateParentEmailOptionsInternal);
		}

		[MonoPInvokeCallback(typeof(OnCreateUserCallbackInternal))]
		internal static void OnCreateUserCallbackInternalImplementation(ref CreateUserCallbackInfoInternal data)
		{
			OnCreateUserCallback onCreateUserCallback;
			CreateUserCallbackInfo createUserCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<CreateUserCallbackInfoInternal, OnCreateUserCallback, CreateUserCallbackInfo>(ref data, out onCreateUserCallback, out createUserCallbackInfo))
			{
				onCreateUserCallback(ref createUserCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnPermissionsUpdateReceivedCallbackInternal))]
		internal static void OnPermissionsUpdateReceivedCallbackInternalImplementation(ref PermissionsUpdateReceivedCallbackInfoInternal data)
		{
			OnPermissionsUpdateReceivedCallback onPermissionsUpdateReceivedCallback;
			PermissionsUpdateReceivedCallbackInfo permissionsUpdateReceivedCallbackInfo;
			if (Helper.TryGetCallback<PermissionsUpdateReceivedCallbackInfoInternal, OnPermissionsUpdateReceivedCallback, PermissionsUpdateReceivedCallbackInfo>(ref data, out onPermissionsUpdateReceivedCallback, out permissionsUpdateReceivedCallbackInfo))
			{
				onPermissionsUpdateReceivedCallback(ref permissionsUpdateReceivedCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnQueryAgeGateCallbackInternal))]
		internal static void OnQueryAgeGateCallbackInternalImplementation(ref QueryAgeGateCallbackInfoInternal data)
		{
			OnQueryAgeGateCallback onQueryAgeGateCallback;
			QueryAgeGateCallbackInfo queryAgeGateCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<QueryAgeGateCallbackInfoInternal, OnQueryAgeGateCallback, QueryAgeGateCallbackInfo>(ref data, out onQueryAgeGateCallback, out queryAgeGateCallbackInfo))
			{
				onQueryAgeGateCallback(ref queryAgeGateCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnQueryPermissionsCallbackInternal))]
		internal static void OnQueryPermissionsCallbackInternalImplementation(ref QueryPermissionsCallbackInfoInternal data)
		{
			OnQueryPermissionsCallback onQueryPermissionsCallback;
			QueryPermissionsCallbackInfo queryPermissionsCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<QueryPermissionsCallbackInfoInternal, OnQueryPermissionsCallback, QueryPermissionsCallbackInfo>(ref data, out onQueryPermissionsCallback, out queryPermissionsCallbackInfo))
			{
				onQueryPermissionsCallback(ref queryPermissionsCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnRequestPermissionsCallbackInternal))]
		internal static void OnRequestPermissionsCallbackInternalImplementation(ref RequestPermissionsCallbackInfoInternal data)
		{
			OnRequestPermissionsCallback onRequestPermissionsCallback;
			RequestPermissionsCallbackInfo requestPermissionsCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<RequestPermissionsCallbackInfoInternal, OnRequestPermissionsCallback, RequestPermissionsCallbackInfo>(ref data, out onRequestPermissionsCallback, out requestPermissionsCallbackInfo))
			{
				onRequestPermissionsCallback(ref requestPermissionsCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnUpdateParentEmailCallbackInternal))]
		internal static void OnUpdateParentEmailCallbackInternalImplementation(ref UpdateParentEmailCallbackInfoInternal data)
		{
			OnUpdateParentEmailCallback onUpdateParentEmailCallback;
			UpdateParentEmailCallbackInfo updateParentEmailCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<UpdateParentEmailCallbackInfoInternal, OnUpdateParentEmailCallback, UpdateParentEmailCallbackInfo>(ref data, out onUpdateParentEmailCallback, out updateParentEmailCallbackInfo))
			{
				onUpdateParentEmailCallback(ref updateParentEmailCallbackInfo);
			}
		}
	}
}
