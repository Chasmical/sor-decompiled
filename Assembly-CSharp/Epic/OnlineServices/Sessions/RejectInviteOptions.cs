using System;

namespace Epic.OnlineServices.Sessions
{
	public struct RejectInviteOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		public Utf8String InviteId { readonly get; set; }
	}
}
