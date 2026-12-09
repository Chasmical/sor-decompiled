using System;

namespace Epic.OnlineServices.Sessions
{
	public struct CreateSessionModificationOptions
	{
		public Utf8String SessionName { readonly get; set; }

		public Utf8String BucketId { readonly get; set; }

		public uint MaxPlayers { readonly get; set; }

		public ProductUserId LocalUserId { readonly get; set; }

		public bool PresenceEnabled { readonly get; set; }

		public Utf8String SessionId { readonly get; set; }

		public bool SanctionsEnabled { readonly get; set; }

		public uint[] AllowedPlatformIds { readonly get; set; }
	}
}
