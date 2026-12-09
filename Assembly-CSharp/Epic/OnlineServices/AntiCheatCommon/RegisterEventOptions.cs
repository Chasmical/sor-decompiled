using System;

namespace Epic.OnlineServices.AntiCheatCommon
{
	public struct RegisterEventOptions
	{
		public uint EventId { readonly get; set; }

		public Utf8String EventName { readonly get; set; }

		public AntiCheatCommonEventType EventType { readonly get; set; }

		public RegisterEventParamDef[] ParamDefs { readonly get; set; }
	}
}
