using System;
using Epic.OnlineServices.AntiCheatCommon;

namespace Epic.OnlineServices.AntiCheatServer
{
	public struct RegisterClientOptions
	{
		public IntPtr ClientHandle { readonly get; set; }

		public AntiCheatCommonClientType ClientType { readonly get; set; }

		public AntiCheatCommonClientPlatform ClientPlatform { readonly get; set; }

		internal Utf8String AccountId_DEPRECATED { readonly get; set; }

		public Utf8String IpAddress { readonly get; set; }

		public ProductUserId UserId { readonly get; set; }

		public int Reserved01 { readonly get; set; }
	}
}
