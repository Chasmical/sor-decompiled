using System;

namespace Epic.OnlineServices.KWS
{
	public struct PermissionsUpdateReceivedCallbackInfo : ICallbackInfo
	{
		public object ClientData { readonly get; set; }

		public ProductUserId LocalUserId { readonly get; set; }

		public Utf8String KWSUserId { readonly get; set; }

		public Utf8String DateOfBirth { readonly get; set; }

		public bool IsMinor { readonly get; set; }

		public Utf8String ParentEmail { readonly get; set; }

		public Result? GetResultCode()
		{
			return null;
		}

		internal void Set(ref PermissionsUpdateReceivedCallbackInfoInternal other)
		{
			this.ClientData = other.ClientData;
			this.LocalUserId = other.LocalUserId;
			this.KWSUserId = other.KWSUserId;
			this.DateOfBirth = other.DateOfBirth;
			this.IsMinor = other.IsMinor;
			this.ParentEmail = other.ParentEmail;
		}
	}
}
