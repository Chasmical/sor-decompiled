using System;

namespace Epic.OnlineServices.Platform
{
	public struct WindowsRTCOptionsPlatformSpecificOptions
	{
		public Utf8String XAudio29DllPath { readonly get; set; }

		internal void Set(ref WindowsRTCOptionsPlatformSpecificOptionsInternal other)
		{
			this.XAudio29DllPath = other.XAudio29DllPath;
		}
	}
}
