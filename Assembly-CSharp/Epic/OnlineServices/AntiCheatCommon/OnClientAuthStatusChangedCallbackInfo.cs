using System;

namespace Epic.OnlineServices.AntiCheatCommon
{
	public struct OnClientAuthStatusChangedCallbackInfo : ICallbackInfo
	{
		public object ClientData { readonly get; set; }

		public IntPtr ClientHandle { readonly get; set; }

		public AntiCheatCommonClientAuthStatus ClientAuthStatus { readonly get; set; }

		public Result? GetResultCode()
		{
			return null;
		}

		internal void Set(ref OnClientAuthStatusChangedCallbackInfoInternal other)
		{
			this.ClientData = other.ClientData;
			this.ClientHandle = other.ClientHandle;
			this.ClientAuthStatus = other.ClientAuthStatus;
		}
	}
}
