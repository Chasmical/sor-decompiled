using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Sessions
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct SessionDetailsInfoInternal : IGettable<SessionDetailsInfo>, ISettable<SessionDetailsInfo>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_SessionId;

		private IntPtr m_HostAddress;

		private uint m_NumOpenPublicConnections;

		private IntPtr m_Settings;

		private IntPtr m_OwnerUserId;

		private IntPtr m_OwnerServerClientId;

		public Utf8String SessionId
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_SessionId, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_SessionId);
			}
		}

		public Utf8String HostAddress
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_HostAddress, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_HostAddress);
			}
		}

		public uint NumOpenPublicConnections
		{
			get
			{
				return this.m_NumOpenPublicConnections;
			}
			set
			{
				this.m_NumOpenPublicConnections = value;
			}
		}

		public SessionDetailsSettings? Settings
		{
			get
			{
				SessionDetailsSettings? sessionDetailsSettings;
				Helper.Get<SessionDetailsSettingsInternal, SessionDetailsSettings>(this.m_Settings, out sessionDetailsSettings);
				return sessionDetailsSettings;
			}
			set
			{
				Helper.Set<SessionDetailsSettings, SessionDetailsSettingsInternal>(ref value, ref this.m_Settings);
			}
		}

		public ProductUserId OwnerUserId
		{
			get
			{
				ProductUserId productUserId;
				Helper.Get<ProductUserId>(this.m_OwnerUserId, out productUserId);
				return productUserId;
			}
			set
			{
				Helper.Set(value, ref this.m_OwnerUserId);
			}
		}

		public Utf8String OwnerServerClientId
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_OwnerServerClientId, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_OwnerServerClientId);
			}
		}

		public void Set(ref SessionDetailsInfo other)
		{
			this.m_ApiVersion = 2;
			this.SessionId = other.SessionId;
			this.HostAddress = other.HostAddress;
			this.NumOpenPublicConnections = other.NumOpenPublicConnections;
			this.Settings = other.Settings;
			this.OwnerUserId = other.OwnerUserId;
			this.OwnerServerClientId = other.OwnerServerClientId;
		}

		public void Set(ref SessionDetailsInfo? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 2;
				this.SessionId = other.Value.SessionId;
				this.HostAddress = other.Value.HostAddress;
				this.NumOpenPublicConnections = other.Value.NumOpenPublicConnections;
				this.Settings = other.Value.Settings;
				this.OwnerUserId = other.Value.OwnerUserId;
				this.OwnerServerClientId = other.Value.OwnerServerClientId;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_SessionId);
			Helper.Dispose(ref this.m_HostAddress);
			Helper.Dispose(ref this.m_Settings);
			Helper.Dispose(ref this.m_OwnerUserId);
			Helper.Dispose(ref this.m_OwnerServerClientId);
		}

		public void Get(out SessionDetailsInfo output)
		{
			output = default(SessionDetailsInfo);
			output.Set(ref this);
		}
	}
}
