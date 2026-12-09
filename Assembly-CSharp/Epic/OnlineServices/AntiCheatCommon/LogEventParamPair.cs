using System;

namespace Epic.OnlineServices.AntiCheatCommon
{
	public struct LogEventParamPair
	{
		public LogEventParamPairParamValue ParamValue { readonly get; set; }

		internal void Set(ref LogEventParamPairInternal other)
		{
			this.ParamValue = other.ParamValue;
		}
	}
}
