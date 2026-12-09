using System;

namespace Epic.OnlineServices.AntiCheatServer
{
	public struct BeginSessionOptions
	{
		public uint RegisterTimeoutSeconds { readonly get; set; }

		public Utf8String ServerName { readonly get; set; }

		public bool EnableGameplayData { readonly get; set; }

		public ProductUserId LocalUserId { readonly get; set; }
	}
}
