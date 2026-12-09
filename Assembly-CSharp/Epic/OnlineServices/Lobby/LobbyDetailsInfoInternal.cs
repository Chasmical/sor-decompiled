using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Lobby
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct LobbyDetailsInfoInternal : IGettable<LobbyDetailsInfo>, ISettable<LobbyDetailsInfo>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LobbyId;

		private IntPtr m_LobbyOwnerUserId;

		private LobbyPermissionLevel m_PermissionLevel;

		private uint m_AvailableSlots;

		private uint m_MaxMembers;

		private int m_AllowInvites;

		private IntPtr m_BucketId;

		private int m_AllowHostMigration;

		private int m_RTCRoomEnabled;

		private int m_AllowJoinById;

		private int m_RejoinAfterKickRequiresInvite;

		private int m_PresenceEnabled;

		private IntPtr m_AllowedPlatformIds;

		private uint m_AllowedPlatformIdsCount;

		public Utf8String LobbyId
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_LobbyId, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_LobbyId);
			}
		}

		public ProductUserId LobbyOwnerUserId
		{
			get
			{
				ProductUserId productUserId;
				Helper.Get<ProductUserId>(this.m_LobbyOwnerUserId, out productUserId);
				return productUserId;
			}
			set
			{
				Helper.Set(value, ref this.m_LobbyOwnerUserId);
			}
		}

		public LobbyPermissionLevel PermissionLevel
		{
			get
			{
				return this.m_PermissionLevel;
			}
			set
			{
				this.m_PermissionLevel = value;
			}
		}

		public uint AvailableSlots
		{
			get
			{
				return this.m_AvailableSlots;
			}
			set
			{
				this.m_AvailableSlots = value;
			}
		}

		public uint MaxMembers
		{
			get
			{
				return this.m_MaxMembers;
			}
			set
			{
				this.m_MaxMembers = value;
			}
		}

		public bool AllowInvites
		{
			get
			{
				bool flag;
				Helper.Get(this.m_AllowInvites, out flag);
				return flag;
			}
			set
			{
				Helper.Set(value, ref this.m_AllowInvites);
			}
		}

		public Utf8String BucketId
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_BucketId, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_BucketId);
			}
		}

		public bool AllowHostMigration
		{
			get
			{
				bool flag;
				Helper.Get(this.m_AllowHostMigration, out flag);
				return flag;
			}
			set
			{
				Helper.Set(value, ref this.m_AllowHostMigration);
			}
		}

		public bool RTCRoomEnabled
		{
			get
			{
				bool flag;
				Helper.Get(this.m_RTCRoomEnabled, out flag);
				return flag;
			}
			set
			{
				Helper.Set(value, ref this.m_RTCRoomEnabled);
			}
		}

		public bool AllowJoinById
		{
			get
			{
				bool flag;
				Helper.Get(this.m_AllowJoinById, out flag);
				return flag;
			}
			set
			{
				Helper.Set(value, ref this.m_AllowJoinById);
			}
		}

		public bool RejoinAfterKickRequiresInvite
		{
			get
			{
				bool flag;
				Helper.Get(this.m_RejoinAfterKickRequiresInvite, out flag);
				return flag;
			}
			set
			{
				Helper.Set(value, ref this.m_RejoinAfterKickRequiresInvite);
			}
		}

		public bool PresenceEnabled
		{
			get
			{
				bool flag;
				Helper.Get(this.m_PresenceEnabled, out flag);
				return flag;
			}
			set
			{
				Helper.Set(value, ref this.m_PresenceEnabled);
			}
		}

		public uint[] AllowedPlatformIds
		{
			get
			{
				uint[] array;
				Helper.Get<uint>(this.m_AllowedPlatformIds, out array, this.m_AllowedPlatformIdsCount);
				return array;
			}
			set
			{
				Helper.Set<uint>(value, ref this.m_AllowedPlatformIds, out this.m_AllowedPlatformIdsCount);
			}
		}

		public void Set(ref LobbyDetailsInfo other)
		{
			this.m_ApiVersion = 3;
			this.LobbyId = other.LobbyId;
			this.LobbyOwnerUserId = other.LobbyOwnerUserId;
			this.PermissionLevel = other.PermissionLevel;
			this.AvailableSlots = other.AvailableSlots;
			this.MaxMembers = other.MaxMembers;
			this.AllowInvites = other.AllowInvites;
			this.BucketId = other.BucketId;
			this.AllowHostMigration = other.AllowHostMigration;
			this.RTCRoomEnabled = other.RTCRoomEnabled;
			this.AllowJoinById = other.AllowJoinById;
			this.RejoinAfterKickRequiresInvite = other.RejoinAfterKickRequiresInvite;
			this.PresenceEnabled = other.PresenceEnabled;
			this.AllowedPlatformIds = other.AllowedPlatformIds;
		}

		public void Set(ref LobbyDetailsInfo? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 3;
				this.LobbyId = other.Value.LobbyId;
				this.LobbyOwnerUserId = other.Value.LobbyOwnerUserId;
				this.PermissionLevel = other.Value.PermissionLevel;
				this.AvailableSlots = other.Value.AvailableSlots;
				this.MaxMembers = other.Value.MaxMembers;
				this.AllowInvites = other.Value.AllowInvites;
				this.BucketId = other.Value.BucketId;
				this.AllowHostMigration = other.Value.AllowHostMigration;
				this.RTCRoomEnabled = other.Value.RTCRoomEnabled;
				this.AllowJoinById = other.Value.AllowJoinById;
				this.RejoinAfterKickRequiresInvite = other.Value.RejoinAfterKickRequiresInvite;
				this.PresenceEnabled = other.Value.PresenceEnabled;
				this.AllowedPlatformIds = other.Value.AllowedPlatformIds;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_LobbyId);
			Helper.Dispose(ref this.m_LobbyOwnerUserId);
			Helper.Dispose(ref this.m_BucketId);
			Helper.Dispose(ref this.m_AllowedPlatformIds);
		}

		public void Get(out LobbyDetailsInfo output)
		{
			output = default(LobbyDetailsInfo);
			output.Set(ref this);
		}
	}
}
