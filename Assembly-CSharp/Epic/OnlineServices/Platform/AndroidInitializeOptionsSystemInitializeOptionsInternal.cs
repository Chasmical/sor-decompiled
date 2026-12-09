using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Platform
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct AndroidInitializeOptionsSystemInitializeOptionsInternal : IGettable<AndroidInitializeOptionsSystemInitializeOptions>, ISettable<AndroidInitializeOptionsSystemInitializeOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_Reserved;

		private IntPtr m_OptionalInternalDirectory;

		private IntPtr m_OptionalExternalDirectory;

		public IntPtr Reserved
		{
			get
			{
				return this.m_Reserved;
			}
			set
			{
				this.m_Reserved = value;
			}
		}

		public Utf8String OptionalInternalDirectory
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_OptionalInternalDirectory, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_OptionalInternalDirectory);
			}
		}

		public Utf8String OptionalExternalDirectory
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_OptionalExternalDirectory, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_OptionalExternalDirectory);
			}
		}

		public void Set(ref AndroidInitializeOptionsSystemInitializeOptions other)
		{
			this.m_ApiVersion = 2;
			this.Reserved = other.Reserved;
			this.OptionalInternalDirectory = other.OptionalInternalDirectory;
			this.OptionalExternalDirectory = other.OptionalExternalDirectory;
		}

		public void Set(ref AndroidInitializeOptionsSystemInitializeOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 2;
				this.m_Reserved = other.Value.Reserved;
				if (this.m_Reserved == IntPtr.Zero)
				{
					Helper.Set<int>(new int[] { 1, 1 }, ref this.m_Reserved);
				}
				this.OptionalInternalDirectory = other.Value.OptionalInternalDirectory;
				this.OptionalExternalDirectory = other.Value.OptionalExternalDirectory;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_Reserved);
			Helper.Dispose(ref this.m_OptionalInternalDirectory);
			Helper.Dispose(ref this.m_OptionalExternalDirectory);
		}

		public void Get(out AndroidInitializeOptionsSystemInitializeOptions output)
		{
			output = default(AndroidInitializeOptionsSystemInitializeOptions);
			output.Set(ref this);
		}
	}
}
