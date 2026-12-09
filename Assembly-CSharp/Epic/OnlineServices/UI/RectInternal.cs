using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.UI
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct RectInternal : IGettable<Rect>, ISettable<Rect>, IDisposable
	{
		private int m_ApiVersion;

		private int m_X;

		private int m_Y;

		private uint m_Width;

		private uint m_Height;

		public int X
		{
			get
			{
				return this.m_X;
			}
			set
			{
				this.m_X = value;
			}
		}

		public int Y
		{
			get
			{
				return this.m_Y;
			}
			set
			{
				this.m_Y = value;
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

		public void Set(ref Rect other)
		{
			this.m_ApiVersion = 1;
			this.X = other.X;
			this.Y = other.Y;
			this.Width = other.Width;
			this.Height = other.Height;
		}

		public void Set(ref Rect? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.X = other.Value.X;
				this.Y = other.Value.Y;
				this.Width = other.Value.Width;
				this.Height = other.Value.Height;
			}
		}

		public void Dispose()
		{
		}

		public void Get(out Rect output)
		{
			output = default(Rect);
			output.Set(ref this);
		}
	}
}
