using System;

namespace Epic.OnlineServices.Sessions
{
	public struct SendInviteOptions
	{
		public Utf8String SessionName { readonly get; set; }

		public ProductUserId LocalUserId { readonly get; set; }

		public ProductUserId TargetUserId { readonly get; set; }
	}
}
