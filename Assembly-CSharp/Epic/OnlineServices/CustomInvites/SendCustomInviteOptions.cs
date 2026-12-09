using System;

namespace Epic.OnlineServices.CustomInvites
{
	public struct SendCustomInviteOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		public ProductUserId[] TargetUserIds { readonly get; set; }
	}
}
