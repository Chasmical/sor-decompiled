using System;

namespace Epic.OnlineServices.Presence
{
	public struct QueryPresenceOptions
	{
		public EpicAccountId LocalUserId { readonly get; set; }

		public EpicAccountId TargetUserId { readonly get; set; }
	}
}
