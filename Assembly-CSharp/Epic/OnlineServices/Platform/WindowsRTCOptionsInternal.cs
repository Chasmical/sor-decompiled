using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Platform
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct WindowsRTCOptionsInternal : IGettable<WindowsRTCOptions>, ISettable<WindowsRTCOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_PlatformSpecificOptions;

		private RTCBackgroundMode m_BackgroundMode;

		public WindowsRTCOptionsPlatformSpecificOptions? PlatformSpecificOptions
		{
			get
			{
				WindowsRTCOptionsPlatformSpecificOptions? windowsRTCOptionsPlatformSpecificOptions;
				Helper.Get<WindowsRTCOptionsPlatformSpecificOptionsInternal, WindowsRTCOptionsPlatformSpecificOptions>(this.m_PlatformSpecificOptions, out windowsRTCOptionsPlatformSpecificOptions);
				return windowsRTCOptionsPlatformSpecificOptions;
			}
			set
			{
				Helper.Set<WindowsRTCOptionsPlatformSpecificOptions, WindowsRTCOptionsPlatformSpecificOptionsInternal>(ref value, ref this.m_PlatformSpecificOptions);
			}
		}

		public RTCBackgroundMode BackgroundMode
		{
			get
			{
				return this.m_BackgroundMode;
			}
			set
			{
				this.m_BackgroundMode = value;
			}
		}

		public void Set(ref WindowsRTCOptions other)
		{
			this.m_ApiVersion = 2;
			this.PlatformSpecificOptions = other.PlatformSpecificOptions;
			this.BackgroundMode = other.BackgroundMode;
		}

		public void Set(ref WindowsRTCOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 2;
				this.PlatformSpecificOptions = other.Value.PlatformSpecificOptions;
				this.BackgroundMode = other.Value.BackgroundMode;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_PlatformSpecificOptions);
		}

		public void Get(out WindowsRTCOptions output)
		{
			output = default(WindowsRTCOptions);
			output.Set(ref this);
		}
	}
}
