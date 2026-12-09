using System;

namespace Epic.OnlineServices.Lobby
{
	public struct PromoteMemberOptions
	{
		public Utf8String LobbyId { readonly get; set; }

		public ProductUserId LocalUserId { readonly get; set; }

		public ProductUserId TargetUserId { readonly get; set; }
	}
}
