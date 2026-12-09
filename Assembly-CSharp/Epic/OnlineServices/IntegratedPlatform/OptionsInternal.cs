using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.IntegratedPlatform
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct OptionsInternal : IGettable<Options>, ISettable<Options>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_Type;

		private IntegratedPlatformManagementFlags m_Flags;

		private IntPtr m_InitOptions;

		public Utf8String Type
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_Type, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_Type);
			}
		}

		public IntegratedPlatformManagementFlags Flags
		{
			get
			{
				return this.m_Flags;
			}
			set
			{
				this.m_Flags = value;
			}
		}

		public IntPtr InitOptions
		{
			get
			{
				return this.m_InitOptions;
			}
			set
			{
				this.m_InitOptions = value;
			}
		}

		public void Set(ref Options other)
		{
			this.m_ApiVersion = 1;
			this.Type = other.Type;
			this.Flags = other.Flags;
			this.InitOptions = other.InitOptions;
		}

		public void Set(ref Options? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.Type = other.Value.Type;
				this.Flags = other.Value.Flags;
				this.InitOptions = other.Value.InitOptions;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_Type);
			Helper.Dispose(ref this.m_InitOptions);
		}

		public void Get(out Options output)
		{
			output = default(Options);
			output.Set(ref this);
		}
	}
}
