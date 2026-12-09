using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.RTCAudio
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct UnregisterPlatformAudioUserOptionsInternal : ISettable<UnregisterPlatformAudioUserOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_UserId;

		public Utf8String UserId
		{
			set
			{
				Helper.Set(value, ref this.m_UserId);
			}
		}

		public void Set(ref UnregisterPlatformAudioUserOptions other)
		{
			this.m_ApiVersion = 1;
			this.UserId = other.UserId;
		}

		public void Set(ref UnregisterPlatformAudioUserOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.UserId = other.Value.UserId;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_UserId);
		}
	}
}
