using System;

namespace Epic.OnlineServices.AntiCheatCommon
{
	public struct SetClientDetailsOptions
	{
		public IntPtr ClientHandle { readonly get; set; }

		public AntiCheatCommonClientFlags ClientFlags { readonly get; set; }

		public AntiCheatCommonClientInput ClientInputMethod { readonly get; set; }
	}
}
