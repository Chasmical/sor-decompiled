using System;

namespace Epic.OnlineServices.AntiCheatCommon
{
	public struct LogEventOptions
	{
		public IntPtr ClientHandle { readonly get; set; }

		public uint EventId { readonly get; set; }

		public LogEventParamPair[] Params { readonly get; set; }
	}
}
