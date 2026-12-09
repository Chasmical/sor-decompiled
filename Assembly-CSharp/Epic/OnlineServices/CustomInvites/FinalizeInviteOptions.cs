using System;

namespace Epic.OnlineServices.CustomInvites
{
	public struct FinalizeInviteOptions
	{
		public ProductUserId TargetUserId { readonly get; set; }

		public ProductUserId LocalUserId { readonly get; set; }

		public Utf8String CustomInviteId { readonly get; set; }

		public Result ProcessingResult { readonly get; set; }
	}
}
