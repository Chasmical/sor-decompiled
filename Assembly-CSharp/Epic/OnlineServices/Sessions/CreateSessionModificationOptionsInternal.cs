using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Sessions
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct CreateSessionModificationOptionsInternal : ISettable<CreateSessionModificationOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_SessionName;

		private IntPtr m_BucketId;

		private uint m_MaxPlayers;

		private IntPtr m_LocalUserId;

		private int m_PresenceEnabled;

		private IntPtr m_SessionId;

		private int m_SanctionsEnabled;

		private IntPtr m_AllowedPlatformIds;

		private uint m_AllowedPlatformIdsCount;

		public Utf8String SessionName
		{
			set
			{
				Helper.Set(value, ref this.m_SessionName);
			}
		}

		public Utf8String BucketId
		{
			set
			{
				Helper.Set(value, ref this.m_BucketId);
			}
		}

		public uint MaxPlayers
		{
			set
			{
				this.m_MaxPlayers = value;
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

		public Utf8String SessionId
		{
			set
			{
				Helper.Set(value, ref this.m_SessionId);
			}
		}

		public bool SanctionsEnabled
		{
			set
			{
				Helper.Set(value, ref this.m_SanctionsEnabled);
			}
		}

		public uint[] AllowedPlatformIds
		{
			set
			{
				Helper.Set<uint>(value, ref this.m_AllowedPlatformIds, out this.m_AllowedPlatformIdsCount);
			}
		}

		public void Set(ref CreateSessionModificationOptions other)
		{
			this.m_ApiVersion = 5;
			this.SessionName = other.SessionName;
			this.BucketId = other.BucketId;
			this.MaxPlayers = other.MaxPlayers;
			this.LocalUserId = other.LocalUserId;
			this.PresenceEnabled = other.PresenceEnabled;
			this.SessionId = other.SessionId;
			this.SanctionsEnabled = other.SanctionsEnabled;
			this.AllowedPlatformIds = other.AllowedPlatformIds;
		}

		public void Set(ref CreateSessionModificationOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 5;
				this.SessionName = other.Value.SessionName;
				this.BucketId = other.Value.BucketId;
				this.MaxPlayers = other.Value.MaxPlayers;
				this.LocalUserId = other.Value.LocalUserId;
				this.PresenceEnabled = other.Value.PresenceEnabled;
				this.SessionId = other.Value.SessionId;
				this.SanctionsEnabled = other.Value.SanctionsEnabled;
				this.AllowedPlatformIds = other.Value.AllowedPlatformIds;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_SessionName);
			Helper.Dispose(ref this.m_BucketId);
			Helper.Dispose(ref this.m_LocalUserId);
			Helper.Dispose(ref this.m_SessionId);
			Helper.Dispose(ref this.m_AllowedPlatformIds);
		}
	}
}
