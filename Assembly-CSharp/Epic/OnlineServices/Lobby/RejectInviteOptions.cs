using System;

namespace Epic.OnlineServices.Lobby
{
	public struct RejectInviteOptions
	{
		public Utf8String InviteId { readonly get; set; }

		public ProductUserId LocalUserId { readonly get; set; }
	}
}
