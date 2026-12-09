using System;

namespace Epic.OnlineServices.Platform
{
	public struct InitializeOptions
	{
		public IntPtr AllocateMemoryFunction { readonly get; set; }

		public IntPtr ReallocateMemoryFunction { readonly get; set; }

		public IntPtr ReleaseMemoryFunction { readonly get; set; }

		public Utf8String ProductName { readonly get; set; }

		public Utf8String ProductVersion { readonly get; set; }

		public IntPtr Reserved { readonly get; set; }

		public IntPtr SystemInitializeOptions { readonly get; set; }

		public InitializeThreadAffinity? OverrideThreadAffinity { readonly get; set; }
	}
}
