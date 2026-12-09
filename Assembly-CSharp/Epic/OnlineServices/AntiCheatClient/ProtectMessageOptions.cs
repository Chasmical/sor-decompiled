using System;

namespace Epic.OnlineServices.AntiCheatClient
{
	public struct ProtectMessageOptions
	{
		public ArraySegment<byte> Data { readonly get; set; }

		public uint OutBufferSizeBytes { readonly get; set; }
	}
}
