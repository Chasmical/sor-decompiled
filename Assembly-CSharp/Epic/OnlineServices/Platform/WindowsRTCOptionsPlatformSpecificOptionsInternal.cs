using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Platform
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct WindowsRTCOptionsPlatformSpecificOptionsInternal : IGettable<WindowsRTCOptionsPlatformSpecificOptions>, ISettable<WindowsRTCOptionsPlatformSpecificOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_XAudio29DllPath;

		public Utf8String XAudio29DllPath
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_XAudio29DllPath, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_XAudio29DllPath);
			}
		}

		public void Set(ref WindowsRTCOptionsPlatformSpecificOptions other)
		{
			this.m_ApiVersion = 1;
			this.XAudio29DllPath = other.XAudio29DllPath;
		}

		public void Set(ref WindowsRTCOptionsPlatformSpecificOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.XAudio29DllPath = other.Value.XAudio29DllPath;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_XAudio29DllPath);
		}

		public void Get(out WindowsRTCOptionsPlatformSpecificOptions output)
		{
			output = default(WindowsRTCOptionsPlatformSpecificOptions);
			output.Set(ref this);
		}
	}
}
