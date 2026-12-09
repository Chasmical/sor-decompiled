using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Platform
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct RTCOptionsInternal : IGettable<RTCOptions>, ISettable<RTCOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_PlatformSpecificOptions;

		private RTCBackgroundMode m_BackgroundMode;

		public IntPtr PlatformSpecificOptions
		{
			get
			{
				return this.m_PlatformSpecificOptions;
			}
			set
			{
				this.m_PlatformSpecificOptions = value;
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

		public void Set(ref RTCOptions other)
		{
			this.m_ApiVersion = 2;
			this.PlatformSpecificOptions = other.PlatformSpecificOptions;
			this.BackgroundMode = other.BackgroundMode;
		}

		public void Set(ref RTCOptions? other)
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

		public void Get(out RTCOptions output)
		{
			output = default(RTCOptions);
			output.Set(ref this);
		}
	}
}
