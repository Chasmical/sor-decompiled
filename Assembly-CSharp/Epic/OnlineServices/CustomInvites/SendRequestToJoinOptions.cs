using System;

namespace Epic.OnlineServices.CustomInvites
{
	public struct SendRequestToJoinOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		public ProductUserId TargetUserId { readonly get; set; }
	}
}
