using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Platform
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct AndroidInitializeOptionsInternal : ISettable<AndroidInitializeOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_AllocateMemoryFunction;

		private IntPtr m_ReallocateMemoryFunction;

		private IntPtr m_ReleaseMemoryFunction;

		private IntPtr m_ProductName;

		private IntPtr m_ProductVersion;

		private IntPtr m_Reserved;

		private IntPtr m_SystemInitializeOptions;

		private IntPtr m_OverrideThreadAffinity;

		public IntPtr AllocateMemoryFunction
		{
			set
			{
				this.m_AllocateMemoryFunction = value;
			}
		}

		public IntPtr ReallocateMemoryFunction
		{
			set
			{
				this.m_ReallocateMemoryFunction = value;
			}
		}

		public IntPtr ReleaseMemoryFunction
		{
			set
			{
				this.m_ReleaseMemoryFunction = value;
			}
		}

		public Utf8String ProductName
		{
			set
			{
				Helper.Set(value, ref this.m_ProductName);
			}
		}

		public Utf8String ProductVersion
		{
			set
			{
				Helper.Set(value, ref this.m_ProductVersion);
			}
		}

		public IntPtr Reserved
		{
			set
			{
				this.m_Reserved = value;
			}
		}

		public AndroidInitializeOptionsSystemInitializeOptions? SystemInitializeOptions
		{
			set
			{
				Helper.Set<AndroidInitializeOptionsSystemInitializeOptions, AndroidInitializeOptionsSystemInitializeOptionsInternal>(ref value, ref this.m_SystemInitializeOptions);
			}
		}

		public InitializeThreadAffinity? OverrideThreadAffinity
		{
			set
			{
				Helper.Set<InitializeThreadAffinity, InitializeThreadAffinityInternal>(ref value, ref this.m_OverrideThreadAffinity);
			}
		}

		public void Set(ref AndroidInitializeOptions other)
		{
			this.m_ApiVersion = 4;
			this.AllocateMemoryFunction = other.AllocateMemoryFunction;
			this.ReallocateMemoryFunction = other.ReallocateMemoryFunction;
			this.ReleaseMemoryFunction = other.ReleaseMemoryFunction;
			this.ProductName = other.ProductName;
			this.ProductVersion = other.ProductVersion;
			this.m_Reserved = other.Reserved;
			if (this.m_Reserved == IntPtr.Zero)
			{
				Helper.Set<int>(new int[] { 1, 1 }, ref this.m_Reserved);
			}
			this.SystemInitializeOptions = other.SystemInitializeOptions;
			this.OverrideThreadAffinity = other.OverrideThreadAffinity;
		}

		public void Set(ref AndroidInitializeOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 4;
				this.AllocateMemoryFunction = other.Value.AllocateMemoryFunction;
				this.ReallocateMemoryFunction = other.Value.ReallocateMemoryFunction;
				this.ReleaseMemoryFunction = other.Value.ReleaseMemoryFunction;
				this.ProductName = other.Value.ProductName;
				this.ProductVersion = other.Value.ProductVersion;
				this.m_Reserved = other.Value.Reserved;
				if (this.m_Reserved == IntPtr.Zero)
				{
					Helper.Set<int>(new int[] { 1, 1 }, ref this.m_Reserved);
				}
				this.SystemInitializeOptions = other.Value.SystemInitializeOptions;
				this.OverrideThreadAffinity = other.Value.OverrideThreadAffinity;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_AllocateMemoryFunction);
			Helper.Dispose(ref this.m_ReallocateMemoryFunction);
			Helper.Dispose(ref this.m_ReleaseMemoryFunction);
			Helper.Dispose(ref this.m_ProductName);
			Helper.Dispose(ref this.m_ProductVersion);
			Helper.Dispose(ref this.m_Reserved);
			Helper.Dispose(ref this.m_SystemInitializeOptions);
			Helper.Dispose(ref this.m_OverrideThreadAffinity);
		}
	}
}
