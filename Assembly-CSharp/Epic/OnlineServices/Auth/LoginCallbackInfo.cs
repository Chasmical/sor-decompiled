using System;

namespace Epic.OnlineServices.Auth
{
	public struct LoginCallbackInfo : ICallbackInfo
	{
		public Result ResultCode { readonly get; set; }

		public object ClientData { readonly get; set; }

		public EpicAccountId LocalUserId { readonly get; set; }

		public PinGrantInfo? PinGrantInfo { readonly get; set; }

		public ContinuanceToken ContinuanceToken { readonly get; set; }

		internal AccountFeatureRestrictedInfo? AccountFeatureRestrictedInfo_DEPRECATED { readonly get; set; }

		public EpicAccountId SelectedAccountId { readonly get; set; }

		public Result? GetResultCode()
		{
			return new Result?(this.ResultCode);
		}

		internal void Set(ref LoginCallbackInfoInternal other)
		{
			this.ResultCode = other.ResultCode;
			this.ClientData = other.ClientData;
			this.LocalUserId = other.LocalUserId;
			this.PinGrantInfo = other.PinGrantInfo;
			this.ContinuanceToken = other.ContinuanceToken;
			this.AccountFeatureRestrictedInfo_DEPRECATED = other.AccountFeatureRestrictedInfo_DEPRECATED;
			this.SelectedAccountId = other.SelectedAccountId;
		}
	}
}
