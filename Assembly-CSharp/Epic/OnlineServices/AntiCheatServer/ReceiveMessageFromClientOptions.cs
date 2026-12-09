using System;

namespace Epic.OnlineServices.AntiCheatServer
{
	public struct ReceiveMessageFromClientOptions
	{
		public IntPtr ClientHandle { readonly get; set; }

		public ArraySegment<byte> Data { readonly get; set; }
	}
}
