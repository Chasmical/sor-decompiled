using System;

namespace Epic.OnlineServices.Lobby
{
	public struct LobbyDetailsMemberInfo
	{
		public ProductUserId UserId { readonly get; set; }

		public uint Platform { readonly get; set; }

		public bool AllowsCrossplay { readonly get; set; }

		internal void Set(ref LobbyDetailsMemberInfoInternal other)
		{
			this.UserId = other.UserId;
			this.Platform = other.Platform;
			this.AllowsCrossplay = other.AllowsCrossplay;
		}
	}
}
