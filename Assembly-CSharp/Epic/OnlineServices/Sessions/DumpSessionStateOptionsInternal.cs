using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Sessions
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct DumpSessionStateOptionsInternal : ISettable<DumpSessionStateOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_SessionName;

		public Utf8String SessionName
		{
			set
			{
				Helper.Set(value, ref this.m_SessionName);
			}
		}

		public void Set(ref DumpSessionStateOptions other)
		{
			this.m_ApiVersion = 1;
			this.SessionName = other.SessionName;
		}

		public void Set(ref DumpSessionStateOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.SessionName = other.Value.SessionName;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_SessionName);
		}
	}
}
