using System;
using System.Runtime.InteropServices;
using Epic.OnlineServices.AntiCheatCommon;

namespace Epic.OnlineServices.AntiCheatServer
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct RegisterClientOptionsInternal : ISettable<RegisterClientOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_ClientHandle;

		private AntiCheatCommonClientType m_ClientType;

		private AntiCheatCommonClientPlatform m_ClientPlatform;

		private IntPtr m_AccountId_DEPRECATED;

		private IntPtr m_IpAddress;

		private IntPtr m_UserId;

		private int m_Reserved01;

		public IntPtr ClientHandle
		{
			set
			{
				this.m_ClientHandle = value;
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

		public ProductUserId UserId
		{
			set
			{
				Helper.Set(value, ref this.m_UserId);
			}
		}

		public int Reserved01
		{
			set
			{
				this.m_Reserved01 = value;
			}
		}

		public void Set(ref RegisterClientOptions other)
		{
			this.m_ApiVersion = 3;
			this.ClientHandle = other.ClientHandle;
			this.ClientType = other.ClientType;
			this.ClientPlatform = other.ClientPlatform;
			this.AccountId_DEPRECATED = other.AccountId_DEPRECATED;
			this.IpAddress = other.IpAddress;
			this.UserId = other.UserId;
			this.Reserved01 = other.Reserved01;
		}

		public void Set(ref RegisterClientOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 3;
				this.ClientHandle = other.Value.ClientHandle;
				this.ClientType = other.Value.ClientType;
				this.ClientPlatform = other.Value.ClientPlatform;
				this.AccountId_DEPRECATED = other.Value.AccountId_DEPRECATED;
				this.IpAddress = other.Value.IpAddress;
				this.UserId = other.Value.UserId;
				this.Reserved01 = other.Value.Reserved01;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_ClientHandle);
			Helper.Dispose(ref this.m_AccountId_DEPRECATED);
			Helper.Dispose(ref this.m_IpAddress);
			Helper.Dispose(ref this.m_UserId);
		}
	}
}
