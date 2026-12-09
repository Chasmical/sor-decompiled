using System;

namespace Epic.OnlineServices.Sessions
{
	public struct GetInviteIdByIndexOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		public uint Index { readonly get; set; }
	}
}
