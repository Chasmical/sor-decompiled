using System;

namespace Epic.OnlineServices.Lobby
{
	public struct GetInviteIdByIndexOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		public uint Index { readonly get; set; }
	}
}
