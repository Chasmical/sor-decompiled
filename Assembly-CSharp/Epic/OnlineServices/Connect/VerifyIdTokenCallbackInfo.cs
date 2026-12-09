using System;

namespace Epic.OnlineServices.Connect
{
	public struct VerifyIdTokenCallbackInfo : ICallbackInfo
	{
		public Result ResultCode { readonly get; set; }

		public object ClientData { readonly get; set; }

		public ProductUserId ProductUserId { readonly get; set; }

		public bool IsAccountInfoPresent { readonly get; set; }

		public ExternalAccountType AccountIdType { readonly get; set; }

		public Utf8String AccountId { readonly get; set; }

		public Utf8String Platform { readonly get; set; }

		public Utf8String DeviceType { readonly get; set; }

		public Utf8String ClientId { readonly get; set; }

		public Utf8String ProductId { readonly get; set; }

		public Utf8String SandboxId { readonly get; set; }

		public Utf8String DeploymentId { readonly get; set; }

		public Result? GetResultCode()
		{
			return new Result?(this.ResultCode);
		}

		internal void Set(ref VerifyIdTokenCallbackInfoInternal other)
		{
			this.ResultCode = other.ResultCode;
			this.ClientData = other.ClientData;
			this.ProductUserId = other.ProductUserId;
			this.IsAccountInfoPresent = other.IsAccountInfoPresent;
			this.AccountIdType = other.AccountIdType;
			this.AccountId = other.AccountId;
			this.Platform = other.Platform;
			this.DeviceType = other.DeviceType;
			this.ClientId = other.ClientId;
			this.ProductId = other.ProductId;
			this.SandboxId = other.SandboxId;
			this.DeploymentId = other.DeploymentId;
		}
	}
}
