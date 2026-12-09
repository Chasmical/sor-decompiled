using System;

namespace Epic.OnlineServices.UI
{
	public struct Rect
	{
		public int X { readonly get; set; }

		public int Y { readonly get; set; }

		public uint Width { readonly get; set; }

		public uint Height { readonly get; set; }

		internal void Set(ref RectInternal other)
		{
			this.X = other.X;
			this.Y = other.Y;
			this.Width = other.Width;
			this.Height = other.Height;
		}
	}
}
