using System;

namespace Epic.OnlineServices.UserInfo
{
	public struct QueryUserInfoByExternalAccountCallbackInfo : ICallbackInfo
	{
		public Result ResultCode { readonly get; set; }

		public object ClientData { readonly get; set; }

		public EpicAccountId LocalUserId { readonly get; set; }

		public Utf8String ExternalAccountId { readonly get; set; }

		public ExternalAccountType AccountType { readonly get; set; }

		public EpicAccountId TargetUserId { readonly get; set; }

		public Result? GetResultCode()
		{
			return new Result?(this.ResultCode);
		}

		internal void Set(ref QueryUserInfoByExternalAccountCallbackInfoInternal other)
		{
			this.ResultCode = other.ResultCode;
			this.ClientData = other.ClientData;
			this.LocalUserId = other.LocalUserId;
			this.ExternalAccountId = other.ExternalAccountId;
			this.AccountType = other.AccountType;
			this.TargetUserId = other.TargetUserId;
		}
	}
}
