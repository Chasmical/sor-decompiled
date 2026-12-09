using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.IntegratedPlatform
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct SteamOptionsInternal : IGettable<SteamOptions>, ISettable<SteamOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_OverrideLibraryPath;

		private uint m_SteamMajorVersion;

		private uint m_SteamMinorVersion;

		private IntPtr m_SteamApiInterfaceVersionsArray;

		private uint m_SteamApiInterfaceVersionsArrayBytes;

		public Utf8String OverrideLibraryPath
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_OverrideLibraryPath, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_OverrideLibraryPath);
			}
		}

		public uint SteamMajorVersion
		{
			get
			{
				return this.m_SteamMajorVersion;
			}
			set
			{
				this.m_SteamMajorVersion = value;
			}
		}

		public uint SteamMinorVersion
		{
			get
			{
				return this.m_SteamMinorVersion;
			}
			set
			{
				this.m_SteamMinorVersion = value;
			}
		}

		public Utf8String SteamApiInterfaceVersionsArray
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_SteamApiInterfaceVersionsArray, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_SteamApiInterfaceVersionsArray);
			}
		}

		public uint SteamApiInterfaceVersionsArrayBytes
		{
			get
			{
				return this.m_SteamApiInterfaceVersionsArrayBytes;
			}
			set
			{
				this.m_SteamApiInterfaceVersionsArrayBytes = value;
			}
		}

		public void Set(ref SteamOptions other)
		{
			this.m_ApiVersion = 3;
			this.OverrideLibraryPath = other.OverrideLibraryPath;
			this.SteamMajorVersion = other.SteamMajorVersion;
			this.SteamMinorVersion = other.SteamMinorVersion;
			this.SteamApiInterfaceVersionsArray = other.SteamApiInterfaceVersionsArray;
			this.SteamApiInterfaceVersionsArrayBytes = other.SteamApiInterfaceVersionsArrayBytes;
		}

		public void Set(ref SteamOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 3;
				this.OverrideLibraryPath = other.Value.OverrideLibraryPath;
				this.SteamMajorVersion = other.Value.SteamMajorVersion;
				this.SteamMinorVersion = other.Value.SteamMinorVersion;
				this.SteamApiInterfaceVersionsArray = other.Value.SteamApiInterfaceVersionsArray;
				this.SteamApiInterfaceVersionsArrayBytes = other.Value.SteamApiInterfaceVersionsArrayBytes;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_OverrideLibraryPath);
			Helper.Dispose(ref this.m_SteamApiInterfaceVersionsArray);
		}

		public void Get(out SteamOptions output)
		{
			output = default(SteamOptions);
			output.Set(ref this);
		}
	}
}
