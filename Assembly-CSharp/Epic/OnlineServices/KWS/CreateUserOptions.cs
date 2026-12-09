using System;

namespace Epic.OnlineServices.KWS
{
	public struct CreateUserOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		public Utf8String DateOfBirth { readonly get; set; }

		public Utf8String ParentEmail { readonly get; set; }
	}
}
