using System;

namespace Epic.OnlineServices.Ecom
{
	public struct KeyImageInfo
	{
		public Utf8String Type { readonly get; set; }

		public Utf8String Url { readonly get; set; }

		public uint Width { readonly get; set; }

		public uint Height { readonly get; set; }

		internal void Set(ref KeyImageInfoInternal other)
		{
			this.Type = other.Type;
			this.Url = other.Url;
			this.Width = other.Width;
			this.Height = other.Height;
		}
	}
}
