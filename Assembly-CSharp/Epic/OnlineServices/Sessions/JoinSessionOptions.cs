using System;

namespace Epic.OnlineServices.Sessions
{
	public struct JoinSessionOptions
	{
		public Utf8String SessionName { readonly get; set; }

		public SessionDetails SessionHandle { readonly get; set; }

		public ProductUserId LocalUserId { readonly get; set; }

		public bool PresenceEnabled { readonly get; set; }
	}
}
