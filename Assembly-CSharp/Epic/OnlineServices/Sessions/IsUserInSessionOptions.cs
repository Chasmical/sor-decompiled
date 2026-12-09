using System;

namespace Epic.OnlineServices.Sessions
{
	public struct IsUserInSessionOptions
	{
		public Utf8String SessionName { readonly get; set; }

		public ProductUserId TargetUserId { readonly get; set; }
	}
}
