using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Ecom
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct KeyImageInfoInternal : IGettable<KeyImageInfo>, ISettable<KeyImageInfo>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_Type;

		private IntPtr m_Url;

		private uint m_Width;

		private uint m_Height;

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

		public Utf8String Url
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_Url, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_Url);
			}
		}

		public uint Width
		{
			get
			{
				return this.m_Width;
			}
			set
			{
				this.m_Width = value;
			}
		}

		public uint Height
		{
			get
			{
				return this.m_Height;
			}
			set
			{
				this.m_Height = value;
			}
		}

		public void Set(ref KeyImageInfo other)
		{
			this.m_ApiVersion = 1;
			this.Type = other.Type;
			this.Url = other.Url;
			this.Width = other.Width;
			this.Height = other.Height;
		}

		public void Set(ref KeyImageInfo? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.Type = other.Value.Type;
				this.Url = other.Value.Url;
				this.Width = other.Value.Width;
				this.Height = other.Value.Height;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_Type);
			Helper.Dispose(ref this.m_Url);
		}

		public void Get(out KeyImageInfo output)
		{
			output = default(KeyImageInfo);
			output.Set(ref this);
		}
	}
}
