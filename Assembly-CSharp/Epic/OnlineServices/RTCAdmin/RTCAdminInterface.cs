using System;

namespace Epic.OnlineServices.RTCAdmin
{
	public sealed class RTCAdminInterface : Handle
	{
		public const int CopyusertokenbyindexApiLatest = 2;

		public const int CopyusertokenbyuseridApiLatest = 2;

		public const int KickApiLatest = 1;

		public const int QueryjoinroomtokenApiLatest = 2;

		public const int SetparticipanthardmuteApiLatest = 1;

		public const int UsertokenApiLatest = 1;

		public RTCAdminInterface()
		{
		}

		public RTCAdminInterface(IntPtr innerHandle)
			: base(innerHandle)
		{
		}

		public Result CopyUserTokenByIndex(ref CopyUserTokenByIndexOptions options, out UserToken? outUserToken)
		{
			CopyUserTokenByIndexOptionsInternal copyUserTokenByIndexOptionsInternal = default(CopyUserTokenByIndexOptionsInternal);
			copyUserTokenByIndexOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_RTCAdmin_CopyUserTokenByIndex(base.InnerHandle, ref copyUserTokenByIndexOptionsInternal, ref zero);
			Helper.Dispose<CopyUserTokenByIndexOptionsInternal>(ref copyUserTokenByIndexOptionsInternal);
			Helper.Get<UserTokenInternal, UserToken>(zero, out outUserToken);
			if (outUserToken != null)
			{
				Bindings.EOS_RTCAdmin_UserToken_Release(zero);
			}
			return result;
		}

		public Result CopyUserTokenByUserId(ref CopyUserTokenByUserIdOptions options, out UserToken? outUserToken)
		{
			CopyUserTokenByUserIdOptionsInternal copyUserTokenByUserIdOptionsInternal = default(CopyUserTokenByUserIdOptionsInternal);
			copyUserTokenByUserIdOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_RTCAdmin_CopyUserTokenByUserId(base.InnerHandle, ref copyUserTokenByUserIdOptionsInternal, ref zero);
			Helper.Dispose<CopyUserTokenByUserIdOptionsInternal>(ref copyUserTokenByUserIdOptionsInternal);
			Helper.Get<UserTokenInternal, UserToken>(zero, out outUserToken);
			if (outUserToken != null)
			{
				Bindings.EOS_RTCAdmin_UserToken_Release(zero);
			}
			return result;
		}

		public void Kick(ref KickOptions options, object clientData, OnKickCompleteCallback completionDelegate)
		{
			KickOptionsInternal kickOptionsInternal = default(KickOptionsInternal);
			kickOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnKickCompleteCallbackInternal onKickCompleteCallbackInternal = new OnKickCompleteCallbackInternal(RTCAdminInterface.OnKickCompleteCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onKickCompleteCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_RTCAdmin_Kick(base.InnerHandle, ref kickOptionsInternal, zero, onKickCompleteCallbackInternal);
			Helper.Dispose<KickOptionsInternal>(ref kickOptionsInternal);
		}

		public void QueryJoinRoomToken(ref QueryJoinRoomTokenOptions options, object clientData, OnQueryJoinRoomTokenCompleteCallback completionDelegate)
		{
			QueryJoinRoomTokenOptionsInternal queryJoinRoomTokenOptionsInternal = default(QueryJoinRoomTokenOptionsInternal);
			queryJoinRoomTokenOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnQueryJoinRoomTokenCompleteCallbackInternal onQueryJoinRoomTokenCompleteCallbackInternal = new OnQueryJoinRoomTokenCompleteCallbackInternal(RTCAdminInterface.OnQueryJoinRoomTokenCompleteCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onQueryJoinRoomTokenCompleteCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_RTCAdmin_QueryJoinRoomToken(base.InnerHandle, ref queryJoinRoomTokenOptionsInternal, zero, onQueryJoinRoomTokenCompleteCallbackInternal);
			Helper.Dispose<QueryJoinRoomTokenOptionsInternal>(ref queryJoinRoomTokenOptionsInternal);
		}

		public void SetParticipantHardMute(ref SetParticipantHardMuteOptions options, object clientData, OnSetParticipantHardMuteCompleteCallback completionDelegate)
		{
			SetParticipantHardMuteOptionsInternal setParticipantHardMuteOptionsInternal = default(SetParticipantHardMuteOptionsInternal);
			setParticipantHardMuteOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnSetParticipantHardMuteCompleteCallbackInternal onSetParticipantHardMuteCompleteCallbackInternal = new OnSetParticipantHardMuteCompleteCallbackInternal(RTCAdminInterface.OnSetParticipantHardMuteCompleteCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onSetParticipantHardMuteCompleteCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_RTCAdmin_SetParticipantHardMute(base.InnerHandle, ref setParticipantHardMuteOptionsInternal, zero, onSetParticipantHardMuteCompleteCallbackInternal);
			Helper.Dispose<SetParticipantHardMuteOptionsInternal>(ref setParticipantHardMuteOptionsInternal);
		}

		[MonoPInvokeCallback(typeof(OnKickCompleteCallbackInternal))]
		internal static void OnKickCompleteCallbackInternalImplementation(ref KickCompleteCallbackInfoInternal data)
		{
			OnKickCompleteCallback onKickCompleteCallback;
			KickCompleteCallbackInfo kickCompleteCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<KickCompleteCallbackInfoInternal, OnKickCompleteCallback, KickCompleteCallbackInfo>(ref data, out onKickCompleteCallback, out kickCompleteCallbackInfo))
			{
				onKickCompleteCallback(ref kickCompleteCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnQueryJoinRoomTokenCompleteCallbackInternal))]
		internal static void OnQueryJoinRoomTokenCompleteCallbackInternalImplementation(ref QueryJoinRoomTokenCompleteCallbackInfoInternal data)
		{
			OnQueryJoinRoomTokenCompleteCallback onQueryJoinRoomTokenCompleteCallback;
			QueryJoinRoomTokenCompleteCallbackInfo queryJoinRoomTokenCompleteCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<QueryJoinRoomTokenCompleteCallbackInfoInternal, OnQueryJoinRoomTokenCompleteCallback, QueryJoinRoomTokenCompleteCallbackInfo>(ref data, out onQueryJoinRoomTokenCompleteCallback, out queryJoinRoomTokenCompleteCallbackInfo))
			{
				onQueryJoinRoomTokenCompleteCallback(ref queryJoinRoomTokenCompleteCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnSetParticipantHardMuteCompleteCallbackInternal))]
		internal static void OnSetParticipantHardMuteCompleteCallbackInternalImplementation(ref SetParticipantHardMuteCompleteCallbackInfoInternal data)
		{
			OnSetParticipantHardMuteCompleteCallback onSetParticipantHardMuteCompleteCallback;
			SetParticipantHardMuteCompleteCallbackInfo setParticipantHardMuteCompleteCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<SetParticipantHardMuteCompleteCallbackInfoInternal, OnSetParticipantHardMuteCompleteCallback, SetParticipantHardMuteCompleteCallbackInfo>(ref data, out onSetParticipantHardMuteCompleteCallback, out setParticipantHardMuteCompleteCallbackInfo))
			{
				onSetParticipantHardMuteCompleteCallback(ref setParticipantHardMuteCompleteCallbackInfo);
			}
		}
	}
}
