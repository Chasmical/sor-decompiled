using System;
using System.Runtime.InteropServices;
using Epic.OnlineServices.AntiCheatCommon;

namespace Epic.OnlineServices.AntiCheatClient
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct RegisterPeerOptionsInternal : ISettable<RegisterPeerOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_PeerHandle;

		private AntiCheatCommonClientType m_ClientType;

		private AntiCheatCommonClientPlatform m_ClientPlatform;

		private uint m_AuthenticationTimeout;

		private IntPtr m_AccountId_DEPRECATED;

		private IntPtr m_IpAddress;

		private IntPtr m_PeerProductUserId;

		public IntPtr PeerHandle
		{
			set
			{
				this.m_PeerHandle = value;
			}
		}

		public AntiCheatCommonClientType ClientType
		{
			set
			{
				this.m_ClientType = value;
			}
		}

		public AntiCheatCommonClientPlatform ClientPlatform
		{
			set
			{
				this.m_ClientPlatform = value;
			}
		}

		public uint AuthenticationTimeout
		{
			set
			{
				this.m_AuthenticationTimeout = value;
			}
		}

		public Utf8String AccountId_DEPRECATED
		{
			set
			{
				Helper.Set(value, ref this.m_AccountId_DEPRECATED);
			}
		}

		public Utf8String IpAddress
		{
			set
			{
				Helper.Set(value, ref this.m_IpAddress);
			}
		}

		public ProductUserId PeerProductUserId
		{
			set
			{
				Helper.Set(value, ref this.m_PeerProductUserId);
			}
		}

		public void Set(ref RegisterPeerOptions other)
		{
			this.m_ApiVersion = 3;
			this.PeerHandle = other.PeerHandle;
			this.ClientType = other.ClientType;
			this.ClientPlatform = other.ClientPlatform;
			this.AuthenticationTimeout = other.AuthenticationTimeout;
			this.AccountId_DEPRECATED = other.AccountId_DEPRECATED;
			this.IpAddress = other.IpAddress;
			this.PeerProductUserId = other.PeerProductUserId;
		}

		public void Set(ref RegisterPeerOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 3;
				this.PeerHandle = other.Value.PeerHandle;
				this.ClientType = other.Value.ClientType;
				this.ClientPlatform = other.Value.ClientPlatform;
				this.AuthenticationTimeout = other.Value.AuthenticationTimeout;
				this.AccountId_DEPRECATED = other.Value.AccountId_DEPRECATED;
				this.IpAddress = other.Value.IpAddress;
				this.PeerProductUserId = other.Value.PeerProductUserId;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_PeerHandle);
			Helper.Dispose(ref this.m_AccountId_DEPRECATED);
			Helper.Dispose(ref this.m_IpAddress);
			Helper.Dispose(ref this.m_PeerProductUserId);
		}
	}
}
