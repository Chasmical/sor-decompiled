using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Sessions
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct JoinSessionOptionsInternal : ISettable<JoinSessionOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_SessionName;

		private IntPtr m_SessionHandle;

		private IntPtr m_LocalUserId;

		private int m_PresenceEnabled;

		public Utf8String SessionName
		{
			set
			{
				Helper.Set(value, ref this.m_SessionName);
			}
		}

		public SessionDetails SessionHandle
		{
			set
			{
				Helper.Set(value, ref this.m_SessionHandle);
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

		public void Set(ref JoinSessionOptions other)
		{
			this.m_ApiVersion = 2;
			this.SessionName = other.SessionName;
			this.SessionHandle = other.SessionHandle;
			this.LocalUserId = other.LocalUserId;
			this.PresenceEnabled = other.PresenceEnabled;
		}

		public void Set(ref JoinSessionOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 2;
				this.SessionName = other.Value.SessionName;
				this.SessionHandle = other.Value.SessionHandle;
				this.LocalUserId = other.Value.LocalUserId;
				this.PresenceEnabled = other.Value.PresenceEnabled;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_SessionName);
			Helper.Dispose(ref this.m_SessionHandle);
			Helper.Dispose(ref this.m_LocalUserId);
		}
	}
}
