using System;

namespace Epic.OnlineServices.AntiCheatCommon
{
	public struct OnMessageToClientCallbackInfo : ICallbackInfo
	{
		public object ClientData { readonly get; set; }

		public IntPtr ClientHandle { readonly get; set; }

		public ArraySegment<byte> MessageData { readonly get; set; }

		public Result? GetResultCode()
		{
			return null;
		}

		internal void Set(ref OnMessageToClientCallbackInfoInternal other)
		{
			this.ClientData = other.ClientData;
			this.ClientHandle = other.ClientHandle;
			this.MessageData = other.MessageData;
		}
	}
}
