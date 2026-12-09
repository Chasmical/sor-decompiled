using System;

namespace Epic.OnlineServices.RTCAdmin
{
	public struct QueryJoinRoomTokenCompleteCallbackInfo : ICallbackInfo
	{
		public Result ResultCode { readonly get; set; }

		public object ClientData { readonly get; set; }

		public Utf8String RoomName { readonly get; set; }

		public Utf8String ClientBaseUrl { readonly get; set; }

		public uint QueryId { readonly get; set; }

		public uint TokenCount { readonly get; set; }

		public Result? GetResultCode()
		{
			return new Result?(this.ResultCode);
		}

		internal void Set(ref QueryJoinRoomTokenCompleteCallbackInfoInternal other)
		{
			this.ResultCode = other.ResultCode;
			this.ClientData = other.ClientData;
			this.RoomName = other.RoomName;
			this.ClientBaseUrl = other.ClientBaseUrl;
			this.QueryId = other.QueryId;
			this.TokenCount = other.TokenCount;
		}
	}
}
