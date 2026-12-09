using System;

namespace Epic.OnlineServices.AntiCheatClient
{
	public struct BeginSessionOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		public AntiCheatClientMode Mode { readonly get; set; }
	}
}
