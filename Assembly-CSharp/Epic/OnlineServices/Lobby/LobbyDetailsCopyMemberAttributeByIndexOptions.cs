using System;

namespace Epic.OnlineServices.Lobby
{
	public struct LobbyDetailsCopyMemberAttributeByIndexOptions
	{
		public ProductUserId TargetUserId { readonly get; set; }

		public uint AttrIndex { readonly get; set; }
	}
}
