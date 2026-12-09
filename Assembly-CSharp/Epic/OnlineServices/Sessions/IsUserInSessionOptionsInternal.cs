using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Sessions
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct IsUserInSessionOptionsInternal : ISettable<IsUserInSessionOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_SessionName;

		private IntPtr m_TargetUserId;

		public Utf8String SessionName
		{
			set
			{
				Helper.Set(value, ref this.m_SessionName);
			}
		}

		public ProductUserId TargetUserId
		{
			set
			{
				Helper.Set(value, ref this.m_TargetUserId);
			}
		}

		public void Set(ref IsUserInSessionOptions other)
		{
			this.m_ApiVersion = 1;
			this.SessionName = other.SessionName;
			this.TargetUserId = other.TargetUserId;
		}

		public void Set(ref IsUserInSessionOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.SessionName = other.Value.SessionName;
				this.TargetUserId = other.Value.TargetUserId;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_SessionName);
			Helper.Dispose(ref this.m_TargetUserId);
		}
	}
}
