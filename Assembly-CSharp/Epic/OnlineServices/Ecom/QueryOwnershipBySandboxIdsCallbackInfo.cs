using System;

namespace Epic.OnlineServices.Ecom
{
	public struct QueryOwnershipBySandboxIdsCallbackInfo : ICallbackInfo
	{
		public Result ResultCode { readonly get; set; }

		public object ClientData { readonly get; set; }

		public EpicAccountId LocalUserId { readonly get; set; }

		public SandboxIdItemOwnership[] SandboxIdItemOwnerships { readonly get; set; }

		public Result? GetResultCode()
		{
			return new Result?(this.ResultCode);
		}

		internal void Set(ref QueryOwnershipBySandboxIdsCallbackInfoInternal other)
		{
			this.ResultCode = other.ResultCode;
			this.ClientData = other.ClientData;
			this.LocalUserId = other.LocalUserId;
			this.SandboxIdItemOwnerships = other.SandboxIdItemOwnerships;
		}
	}
}
