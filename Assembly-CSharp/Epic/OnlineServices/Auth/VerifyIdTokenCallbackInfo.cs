using System;

namespace Epic.OnlineServices.Auth
{
	public struct VerifyIdTokenCallbackInfo : ICallbackInfo
	{
		public Result ResultCode { readonly get; set; }

		public object ClientData { readonly get; set; }

		public Utf8String ApplicationId { readonly get; set; }

		public Utf8String ClientId { readonly get; set; }

		public Utf8String ProductId { readonly get; set; }

		public Utf8String SandboxId { readonly get; set; }

		public Utf8String DeploymentId { readonly get; set; }

		public Utf8String DisplayName { readonly get; set; }

		public bool IsExternalAccountInfoPresent { readonly get; set; }

		public ExternalAccountType ExternalAccountIdType { readonly get; set; }

		public Utf8String ExternalAccountId { readonly get; set; }

		public Utf8String ExternalAccountDisplayName { readonly get; set; }

		public Utf8String Platform { readonly get; set; }

		public Result? GetResultCode()
		{
			return new Result?(this.ResultCode);
		}

		internal void Set(ref VerifyIdTokenCallbackInfoInternal other)
		{
			this.ResultCode = other.ResultCode;
			this.ClientData = other.ClientData;
			this.ApplicationId = other.ApplicationId;
			this.ClientId = other.ClientId;
			this.ProductId = other.ProductId;
			this.SandboxId = other.SandboxId;
			this.DeploymentId = other.DeploymentId;
			this.DisplayName = other.DisplayName;
			this.IsExternalAccountInfoPresent = other.IsExternalAccountInfoPresent;
			this.ExternalAccountIdType = other.ExternalAccountIdType;
			this.ExternalAccountId = other.ExternalAccountId;
			this.ExternalAccountDisplayName = other.ExternalAccountDisplayName;
			this.Platform = other.Platform;
		}
	}
}
