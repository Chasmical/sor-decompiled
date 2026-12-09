using System;

namespace Epic.OnlineServices.Platform
{
	[Flags]
	public enum PlatformFlags : ulong
	{
		None = 0UL,
		LoadingInEditor = 1UL,
		DisableOverlay = 2UL,
		DisableSocialOverlay = 4UL,
		Reserved1 = 8UL,
		WindowsEnableOverlayD3D9 = 16UL,
		WindowsEnableOverlayD3D10 = 32UL,
		WindowsEnableOverlayOpengl = 64UL,
		ConsoleEnableOverlayAutomaticUnloading = 128UL
	}
}
