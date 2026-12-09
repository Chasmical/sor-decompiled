using System;

namespace Epic.OnlineServices.Platform
{
	public struct AndroidInitializeOptionsSystemInitializeOptions
	{
		public IntPtr Reserved { readonly get; set; }

		public Utf8String OptionalInternalDirectory { readonly get; set; }

		public Utf8String OptionalExternalDirectory { readonly get; set; }

		internal void Set(ref AndroidInitializeOptionsSystemInitializeOptionsInternal other)
		{
			this.Reserved = other.Reserved;
			this.OptionalInternalDirectory = other.OptionalInternalDirectory;
			this.OptionalExternalDirectory = other.OptionalExternalDirectory;
		}
	}
}
