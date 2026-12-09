using System;

namespace Epic.OnlineServices.AntiCheatServer
{
	public struct SetClientNetworkStateOptions
	{
		public IntPtr ClientHandle { readonly get; set; }

		public bool IsNetworkActive { readonly get; set; }
	}
}
