using System;

namespace Epic.OnlineServices.AntiCheatCommon
{
	public struct LogPlayerReviveOptions
	{
		public IntPtr RevivedPlayerHandle { readonly get; set; }

		public IntPtr ReviverPlayerHandle { readonly get; set; }
	}
}
