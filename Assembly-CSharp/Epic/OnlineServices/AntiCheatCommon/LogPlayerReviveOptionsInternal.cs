using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.AntiCheatCommon
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct LogPlayerReviveOptionsInternal : ISettable<LogPlayerReviveOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_RevivedPlayerHandle;

		private IntPtr m_ReviverPlayerHandle;

		public IntPtr RevivedPlayerHandle
		{
			set
			{
				this.m_RevivedPlayerHandle = value;
			}
		}

		public IntPtr ReviverPlayerHandle
		{
			set
			{
				this.m_ReviverPlayerHandle = value;
			}
		}

		public void Set(ref LogPlayerReviveOptions other)
		{
			this.m_ApiVersion = 1;
			this.RevivedPlayerHandle = other.RevivedPlayerHandle;
			this.ReviverPlayerHandle = other.ReviverPlayerHandle;
		}

		public void Set(ref LogPlayerReviveOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.RevivedPlayerHandle = other.Value.RevivedPlayerHandle;
				this.ReviverPlayerHandle = other.Value.ReviverPlayerHandle;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_RevivedPlayerHandle);
			Helper.Dispose(ref this.m_ReviverPlayerHandle);
		}
	}
}
