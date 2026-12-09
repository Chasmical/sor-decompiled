using System;

namespace Epic.OnlineServices.Presence
{
	public struct SetPresenceOptions
	{
		public EpicAccountId LocalUserId { readonly get; set; }

		public PresenceModification PresenceModificationHandle { readonly get; set; }
	}
}
