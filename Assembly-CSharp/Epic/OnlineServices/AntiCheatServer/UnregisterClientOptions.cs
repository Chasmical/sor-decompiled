using System;

namespace Epic.OnlineServices.AntiCheatServer
{
	public struct UnregisterClientOptions
	{
		public IntPtr ClientHandle { readonly get; set; }
	}
}
