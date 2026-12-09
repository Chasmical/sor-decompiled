using System;

namespace Epic.OnlineServices.ProgressionSnapshot
{
	public struct DeleteSnapshotCallbackInfo : ICallbackInfo
	{
		public Result ResultCode { readonly get; set; }

		public ProductUserId LocalUserId { readonly get; set; }

		public object ClientData { readonly get; set; }

		public Result? GetResultCode()
		{
			return new Result?(this.ResultCode);
		}

		internal void Set(ref DeleteSnapshotCallbackInfoInternal other)
		{
			this.ResultCode = other.ResultCode;
			this.LocalUserId = other.LocalUserId;
			this.ClientData = other.ClientData;
		}
	}
}
