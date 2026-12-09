using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Sessions
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct SessionDetailsSettingsInternal : IGettable<SessionDetailsSettings>, ISettable<SessionDetailsSettings>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_BucketId;

		private uint m_NumPublicConnections;

		private int m_AllowJoinInProgress;

		private OnlineSessionPermissionLevel m_PermissionLevel;

		private int m_InvitesAllowed;

		private int m_SanctionsEnabled;

		private IntPtr m_AllowedPlatformIds;

		private uint m_AllowedPlatformIdsCount;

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

		public uint NumPublicConnections
		{
			get
			{
				return this.m_NumPublicConnections;
			}
			set
			{
				this.m_NumPublicConnections = value;
			}
		}

		public bool AllowJoinInProgress
		{
			get
			{
				bool flag;
				Helper.Get(this.m_AllowJoinInProgress, out flag);
				return flag;
			}
			set
			{
				Helper.Set(value, ref this.m_AllowJoinInProgress);
			}
		}

		public OnlineSessionPermissionLevel PermissionLevel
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

		public bool InvitesAllowed
		{
			get
			{
				bool flag;
				Helper.Get(this.m_InvitesAllowed, out flag);
				return flag;
			}
			set
			{
				Helper.Set(value, ref this.m_InvitesAllowed);
			}
		}

		public bool SanctionsEnabled
		{
			get
			{
				bool flag;
				Helper.Get(this.m_SanctionsEnabled, out flag);
				return flag;
			}
			set
			{
				Helper.Set(value, ref this.m_SanctionsEnabled);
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

		public void Set(ref SessionDetailsSettings other)
		{
			this.m_ApiVersion = 4;
			this.BucketId = other.BucketId;
			this.NumPublicConnections = other.NumPublicConnections;
			this.AllowJoinInProgress = other.AllowJoinInProgress;
			this.PermissionLevel = other.PermissionLevel;
			this.InvitesAllowed = other.InvitesAllowed;
			this.SanctionsEnabled = other.SanctionsEnabled;
			this.AllowedPlatformIds = other.AllowedPlatformIds;
		}

		public void Set(ref SessionDetailsSettings? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 4;
				this.BucketId = other.Value.BucketId;
				this.NumPublicConnections = other.Value.NumPublicConnections;
				this.AllowJoinInProgress = other.Value.AllowJoinInProgress;
				this.PermissionLevel = other.Value.PermissionLevel;
				this.InvitesAllowed = other.Value.InvitesAllowed;
				this.SanctionsEnabled = other.Value.SanctionsEnabled;
				this.AllowedPlatformIds = other.Value.AllowedPlatformIds;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_BucketId);
			Helper.Dispose(ref this.m_AllowedPlatformIds);
		}

		public void Get(out SessionDetailsSettings output)
		{
			output = default(SessionDetailsSettings);
			output.Set(ref this);
		}
	}
}
