using System;

namespace Epic.OnlineServices.Platform
{
	public struct RTCOptions
	{
		public IntPtr PlatformSpecificOptions { readonly get; set; }

		public RTCBackgroundMode BackgroundMode { readonly get; set; }

		internal void Set(ref RTCOptionsInternal other)
		{
			this.PlatformSpecificOptions = other.PlatformSpecificOptions;
			this.BackgroundMode = other.BackgroundMode;
		}
	}
}
