using System;

namespace Epic.OnlineServices.IntegratedPlatform
{
	public struct SteamOptions
	{
		public Utf8String OverrideLibraryPath { readonly get; set; }

		public uint SteamMajorVersion { readonly get; set; }

		public uint SteamMinorVersion { readonly get; set; }

		public Utf8String SteamApiInterfaceVersionsArray { readonly get; set; }

		public uint SteamApiInterfaceVersionsArrayBytes { readonly get; set; }

		internal void Set(ref SteamOptionsInternal other)
		{
			this.OverrideLibraryPath = other.OverrideLibraryPath;
			this.SteamMajorVersion = other.SteamMajorVersion;
			this.SteamMinorVersion = other.SteamMinorVersion;
			this.SteamApiInterfaceVersionsArray = other.SteamApiInterfaceVersionsArray;
			this.SteamApiInterfaceVersionsArrayBytes = other.SteamApiInterfaceVersionsArrayBytes;
		}
	}
}
