using System;

namespace Epic.OnlineServices.CustomInvites
{
	public struct AcceptRequestToJoinOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		public ProductUserId TargetUserId { readonly get; set; }
	}
}
