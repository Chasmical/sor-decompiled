using System;
using Epic.OnlineServices.AntiCheatCommon;

namespace Epic.OnlineServices.AntiCheatClient
{
	public struct RegisterPeerOptions
	{
		public IntPtr PeerHandle { readonly get; set; }

		public AntiCheatCommonClientType ClientType { readonly get; set; }

		public AntiCheatCommonClientPlatform ClientPlatform { readonly get; set; }

		public uint AuthenticationTimeout { readonly get; set; }

		internal Utf8String AccountId_DEPRECATED { readonly get; set; }

		public Utf8String IpAddress { readonly get; set; }

		public ProductUserId PeerProductUserId { readonly get; set; }
	}
}
