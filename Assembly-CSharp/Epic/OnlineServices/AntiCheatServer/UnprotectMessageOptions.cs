using System;

namespace Epic.OnlineServices.AntiCheatServer
{
	public struct UnprotectMessageOptions
	{
		public IntPtr ClientHandle { readonly get; set; }

		public ArraySegment<byte> Data { readonly get; set; }

		public uint OutBufferSizeBytes { readonly get; set; }
	}
}
