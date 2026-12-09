using System;

namespace Epic.OnlineServices.AntiCheatClient
{
	public struct OnMessageToServerCallbackInfo : ICallbackInfo
	{
		public object ClientData { readonly get; set; }

		public ArraySegment<byte> MessageData { readonly get; set; }

		public Result? GetResultCode()
		{
			return null;
		}

		internal void Set(ref OnMessageToServerCallbackInfoInternal other)
		{
			this.ClientData = other.ClientData;
			this.MessageData = other.MessageData;
		}
	}
}
