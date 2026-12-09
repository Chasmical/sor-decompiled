using System;

namespace Epic.OnlineServices.AntiCheatCommon
{
	public struct OnClientActionRequiredCallbackInfo : ICallbackInfo
	{
		public object ClientData { readonly get; set; }

		public IntPtr ClientHandle { readonly get; set; }

		public AntiCheatCommonClientAction ClientAction { readonly get; set; }

		public AntiCheatCommonClientActionReason ActionReasonCode { readonly get; set; }

		public Utf8String ActionReasonDetailsString { readonly get; set; }

		public Result? GetResultCode()
		{
			return null;
		}

		internal void Set(ref OnClientActionRequiredCallbackInfoInternal other)
		{
			this.ClientData = other.ClientData;
			this.ClientHandle = other.ClientHandle;
			this.ClientAction = other.ClientAction;
			this.ActionReasonCode = other.ActionReasonCode;
			this.ActionReasonDetailsString = other.ActionReasonDetailsString;
		}
	}
}
