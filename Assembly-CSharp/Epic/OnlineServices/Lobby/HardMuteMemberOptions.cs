using System;

namespace Epic.OnlineServices.Lobby
{
	public struct HardMuteMemberOptions
	{
		public Utf8String LobbyId { readonly get; set; }

		public ProductUserId LocalUserId { readonly get; set; }

		public ProductUserId TargetUserId { readonly get; set; }

		public bool HardMute { readonly get; set; }
	}
}
