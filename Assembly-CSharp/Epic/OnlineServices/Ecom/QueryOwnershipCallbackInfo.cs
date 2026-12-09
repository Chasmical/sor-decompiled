using System;

namespace Epic.OnlineServices.Ecom
{
	public struct QueryOwnershipCallbackInfo : ICallbackInfo
	{
		public Result ResultCode { readonly get; set; }

		public object ClientData { readonly get; set; }

		public EpicAccountId LocalUserId { readonly get; set; }

		public ItemOwnership[] ItemOwnership { readonly get; set; }

		public Result? GetResultCode()
		{
			return new Result?(this.ResultCode);
		}

		internal void Set(ref QueryOwnershipCallbackInfoInternal other)
		{
			this.ResultCode = other.ResultCode;
			this.ClientData = other.ClientData;
			this.LocalUserId = other.LocalUserId;
			this.ItemOwnership = other.ItemOwnership;
		}
	}
}
