using System;

namespace Epic.OnlineServices.AntiCheatClient
{
	public struct ReceiveMessageFromPeerOptions
	{
		public IntPtr PeerHandle { readonly get; set; }

		public ArraySegment<byte> Data { readonly get; set; }
	}
}
