using System;

namespace Epic.OnlineServices.AntiCheatClient
{
	public struct UnprotectMessageOptions
	{
		public ArraySegment<byte> Data { readonly get; set; }

		public uint OutBufferSizeBytes { readonly get; set; }
	}
}
