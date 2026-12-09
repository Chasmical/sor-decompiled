using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.AntiCheatServer
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct BeginSessionOptionsInternal : ISettable<BeginSessionOptions>, IDisposable
	{
		private int m_ApiVersion;

		private uint m_RegisterTimeoutSeconds;

		private IntPtr m_ServerName;

		private int m_EnableGameplayData;

		private IntPtr m_LocalUserId;

		public uint RegisterTimeoutSeconds
		{
			set
			{
				this.m_RegisterTimeoutSeconds = value;
			}
		}

		public Utf8String ServerName
		{
			set
			{
				Helper.Set(value, ref this.m_ServerName);
			}
		}

		public bool EnableGameplayData
		{
			set
			{
				Helper.Set(value, ref this.m_EnableGameplayData);
			}
		}

		public ProductUserId LocalUserId
		{
			set
			{
				Helper.Set(value, ref this.m_LocalUserId);
			}
		}

		public void Set(ref BeginSessionOptions other)
		{
			this.m_ApiVersion = 3;
			this.RegisterTimeoutSeconds = other.RegisterTimeoutSeconds;
			this.ServerName = other.ServerName;
			this.EnableGameplayData = other.EnableGameplayData;
			this.LocalUserId = other.LocalUserId;
		}

		public void Set(ref BeginSessionOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 3;
				this.RegisterTimeoutSeconds = other.Value.RegisterTimeoutSeconds;
				this.ServerName = other.Value.ServerName;
				this.EnableGameplayData = other.Value.EnableGameplayData;
				this.LocalUserId = other.Value.LocalUserId;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_ServerName);
			Helper.Dispose(ref this.m_LocalUserId);
		}
	}
}
