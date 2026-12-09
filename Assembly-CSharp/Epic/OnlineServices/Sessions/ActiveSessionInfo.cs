using System;

namespace Epic.OnlineServices.Sessions
{
	public struct ActiveSessionInfo
	{
		public Utf8String SessionName { readonly get; set; }

		public ProductUserId LocalUserId { readonly get; set; }

		public OnlineSessionState State { readonly get; set; }

		public SessionDetailsInfo? SessionDetails { readonly get; set; }

		internal void Set(ref ActiveSessionInfoInternal other)
		{
			this.SessionName = other.SessionName;
			this.LocalUserId = other.LocalUserId;
			this.State = other.State;
			this.SessionDetails = other.SessionDetails;
		}
	}
}
