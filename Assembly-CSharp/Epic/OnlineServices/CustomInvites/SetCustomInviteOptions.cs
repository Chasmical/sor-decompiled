using System;

namespace Epic.OnlineServices.CustomInvites
{
	public struct SetCustomInviteOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		public Utf8String Payload { readonly get; set; }
	}
}
