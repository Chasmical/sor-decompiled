using System;

namespace Epic.OnlineServices.Lobby
{
	public struct LobbyDetailsCopyMemberAttributeByKeyOptions
	{
		public ProductUserId TargetUserId { readonly get; set; }

		public Utf8String AttrKey { readonly get; set; }
	}
}
