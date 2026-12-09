using System;

namespace Epic.OnlineServices.IntegratedPlatform
{
	public struct Options
	{
		public Utf8String Type { readonly get; set; }

		public IntegratedPlatformManagementFlags Flags { readonly get; set; }

		public IntPtr InitOptions { readonly get; set; }

		internal void Set(ref OptionsInternal other)
		{
			this.Type = other.Type;
			this.Flags = other.Flags;
			this.InitOptions = other.InitOptions;
		}
	}
}
