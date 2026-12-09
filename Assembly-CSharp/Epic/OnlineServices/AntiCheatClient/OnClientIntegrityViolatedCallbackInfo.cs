using System;

namespace Epic.OnlineServices.AntiCheatClient
{
	public struct OnClientIntegrityViolatedCallbackInfo : ICallbackInfo
	{
		public object ClientData { readonly get; set; }

		public AntiCheatClientViolationType ViolationType { readonly get; set; }

		public Utf8String ViolationMessage { readonly get; set; }

		public Result? GetResultCode()
		{
			return null;
		}

		internal void Set(ref OnClientIntegrityViolatedCallbackInfoInternal other)
		{
			this.ClientData = other.ClientData;
			this.ViolationType = other.ViolationType;
			this.ViolationMessage = other.ViolationMessage;
		}
	}
}
