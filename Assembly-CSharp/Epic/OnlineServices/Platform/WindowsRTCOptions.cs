using System;

namespace Epic.OnlineServices.Platform
{
	public struct WindowsRTCOptions
	{
		public WindowsRTCOptionsPlatformSpecificOptions? PlatformSpecificOptions { readonly get; set; }

		public RTCBackgroundMode BackgroundMode { readonly get; set; }

		internal void Set(ref WindowsRTCOptionsInternal other)
		{
			this.PlatformSpecificOptions = other.PlatformSpecificOptions;
			this.BackgroundMode = other.BackgroundMode;
		}
	}
}
