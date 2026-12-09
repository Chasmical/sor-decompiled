using System;

namespace Epic.OnlineServices.Presence
{
	public struct HasPresenceOptions
	{
		public EpicAccountId LocalUserId { readonly get; set; }

		public EpicAccountId TargetUserId { readonly get; set; }
	}
}
