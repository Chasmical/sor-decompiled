using System;

namespace Epic.OnlineServices.Sanctions
{
	public struct CreatePlayerSanctionAppealOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		public SanctionAppealReason Reason { readonly get; set; }

		public Utf8String ReferenceId { readonly get; set; }
	}
}
