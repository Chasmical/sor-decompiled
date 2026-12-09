using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Lobby
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct JoinLobbyByIdOptionsInternal : ISettable<JoinLobbyByIdOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LobbyId;

		private IntPtr m_LocalUserId;

		private int m_PresenceEnabled;

		private IntPtr m_LocalRTCOptions;

		private int m_CrossplayOptOut;

		private LobbyRTCRoomJoinActionType m_RTCRoomJoinActionType;

		public Utf8String LobbyId
		{
			set
			{
				Helper.Set(value, ref this.m_LobbyId);
			}
		}

		public ProductUserId LocalUserId
		{
			set
			{
				Helper.Set(value, ref this.m_LocalUserId);
			}
		}

		public bool PresenceEnabled
		{
			set
			{
				Helper.Set(value, ref this.m_PresenceEnabled);
			}
		}

		public LocalRTCOptions? LocalRTCOptions
		{
			set
			{
				Helper.Set<LocalRTCOptions, LocalRTCOptionsInternal>(ref value, ref this.m_LocalRTCOptions);
			}
		}

		public bool CrossplayOptOut
		{
			set
			{
				Helper.Set(value, ref this.m_CrossplayOptOut);
			}
		}

		public LobbyRTCRoomJoinActionType RTCRoomJoinActionType
		{
			set
			{
				this.m_RTCRoomJoinActionType = value;
			}
		}

		public void Set(ref JoinLobbyByIdOptions other)
		{
			this.m_ApiVersion = 3;
			this.LobbyId = other.LobbyId;
			this.LocalUserId = other.LocalUserId;
			this.PresenceEnabled = other.PresenceEnabled;
			this.LocalRTCOptions = other.LocalRTCOptions;
			this.CrossplayOptOut = other.CrossplayOptOut;
			this.RTCRoomJoinActionType = other.RTCRoomJoinActionType;
		}

		public void Set(ref JoinLobbyByIdOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 3;
				this.LobbyId = other.Value.LobbyId;
				this.LocalUserId = other.Value.LocalUserId;
				this.PresenceEnabled = other.Value.PresenceEnabled;
				this.LocalRTCOptions = other.Value.LocalRTCOptions;
				this.CrossplayOptOut = other.Value.CrossplayOptOut;
				this.RTCRoomJoinActionType = other.Value.RTCRoomJoinActionType;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_LobbyId);
			Helper.Dispose(ref this.m_LocalUserId);
			Helper.Dispose(ref this.m_LocalRTCOptions);
		}
	}
}
