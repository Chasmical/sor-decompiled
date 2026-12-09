using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Lobby
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct CreateLobbyOptionsInternal : ISettable<CreateLobbyOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private uint m_MaxLobbyMembers;

		private LobbyPermissionLevel m_PermissionLevel;

		private int m_PresenceEnabled;

		private int m_AllowInvites;

		private IntPtr m_BucketId;

		private int m_DisableHostMigration;

		private int m_EnableRTCRoom;

		private IntPtr m_LocalRTCOptions;

		private IntPtr m_LobbyId;

		private int m_EnableJoinById;

		private int m_RejoinAfterKickRequiresInvite;

		private IntPtr m_AllowedPlatformIds;

		private uint m_AllowedPlatformIdsCount;

		private int m_CrossplayOptOut;

		private LobbyRTCRoomJoinActionType m_RTCRoomJoinActionType;

		public ProductUserId LocalUserId
		{
			set
			{
				Helper.Set(value, ref this.m_LocalUserId);
			}
		}

		public uint MaxLobbyMembers
		{
			set
			{
				this.m_MaxLobbyMembers = value;
			}
		}

		public LobbyPermissionLevel PermissionLevel
		{
			set
			{
				this.m_PermissionLevel = value;
			}
		}

		public bool PresenceEnabled
		{
			set
			{
				Helper.Set(value, ref this.m_PresenceEnabled);
			}
		}

		public bool AllowInvites
		{
			set
			{
				Helper.Set(value, ref this.m_AllowInvites);
			}
		}

		public Utf8String BucketId
		{
			set
			{
				Helper.Set(value, ref this.m_BucketId);
			}
		}

		public bool DisableHostMigration
		{
			set
			{
				Helper.Set(value, ref this.m_DisableHostMigration);
			}
		}

		public bool EnableRTCRoom
		{
			set
			{
				Helper.Set(value, ref this.m_EnableRTCRoom);
			}
		}

		public LocalRTCOptions? LocalRTCOptions
		{
			set
			{
				Helper.Set<LocalRTCOptions, LocalRTCOptionsInternal>(ref value, ref this.m_LocalRTCOptions);
			}
		}

		public Utf8String LobbyId
		{
			set
			{
				Helper.Set(value, ref this.m_LobbyId);
			}
		}

		public bool EnableJoinById
		{
			set
			{
				Helper.Set(value, ref this.m_EnableJoinById);
			}
		}

		public bool RejoinAfterKickRequiresInvite
		{
			set
			{
				Helper.Set(value, ref this.m_RejoinAfterKickRequiresInvite);
			}
		}

		public uint[] AllowedPlatformIds
		{
			set
			{
				Helper.Set<uint>(value, ref this.m_AllowedPlatformIds, out this.m_AllowedPlatformIdsCount);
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

		public void Set(ref CreateLobbyOptions other)
		{
			this.m_ApiVersion = 10;
			this.LocalUserId = other.LocalUserId;
			this.MaxLobbyMembers = other.MaxLobbyMembers;
			this.PermissionLevel = other.PermissionLevel;
			this.PresenceEnabled = other.PresenceEnabled;
			this.AllowInvites = other.AllowInvites;
			this.BucketId = other.BucketId;
			this.DisableHostMigration = other.DisableHostMigration;
			this.EnableRTCRoom = other.EnableRTCRoom;
			this.LocalRTCOptions = other.LocalRTCOptions;
			this.LobbyId = other.LobbyId;
			this.EnableJoinById = other.EnableJoinById;
			this.RejoinAfterKickRequiresInvite = other.RejoinAfterKickRequiresInvite;
			this.AllowedPlatformIds = other.AllowedPlatformIds;
			this.CrossplayOptOut = other.CrossplayOptOut;
			this.RTCRoomJoinActionType = other.RTCRoomJoinActionType;
		}

		public void Set(ref CreateLobbyOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 10;
				this.LocalUserId = other.Value.LocalUserId;
				this.MaxLobbyMembers = other.Value.MaxLobbyMembers;
				this.PermissionLevel = other.Value.PermissionLevel;
				this.PresenceEnabled = other.Value.PresenceEnabled;
				this.AllowInvites = other.Value.AllowInvites;
				this.BucketId = other.Value.BucketId;
				this.DisableHostMigration = other.Value.DisableHostMigration;
				this.EnableRTCRoom = other.Value.EnableRTCRoom;
				this.LocalRTCOptions = other.Value.LocalRTCOptions;
				this.LobbyId = other.Value.LobbyId;
				this.EnableJoinById = other.Value.EnableJoinById;
				this.RejoinAfterKickRequiresInvite = other.Value.RejoinAfterKickRequiresInvite;
				this.AllowedPlatformIds = other.Value.AllowedPlatformIds;
				this.CrossplayOptOut = other.Value.CrossplayOptOut;
				this.RTCRoomJoinActionType = other.Value.RTCRoomJoinActionType;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_LocalUserId);
			Helper.Dispose(ref this.m_BucketId);
			Helper.Dispose(ref this.m_LocalRTCOptions);
			Helper.Dispose(ref this.m_LobbyId);
			Helper.Dispose(ref this.m_AllowedPlatformIds);
		}
	}
}
