using System;

namespace Epic.OnlineServices.ProgressionSnapshot
{
	public struct SubmitSnapshotCallbackInfo : ICallbackInfo
	{
		public Result ResultCode { readonly get; set; }

		public uint SnapshotId { readonly get; set; }

		public object ClientData { readonly get; set; }

		public Result? GetResultCode()
		{
			return new Result?(this.ResultCode);
		}

		internal void Set(ref SubmitSnapshotCallbackInfoInternal other)
		{
			this.ResultCode = other.ResultCode;
			this.SnapshotId = other.SnapshotId;
			this.ClientData = other.ClientData;
		}
	}
}
