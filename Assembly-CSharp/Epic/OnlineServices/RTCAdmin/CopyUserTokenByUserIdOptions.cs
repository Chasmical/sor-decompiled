using System;

namespace Epic.OnlineServices.RTCAdmin
{
	public struct CopyUserTokenByUserIdOptions
	{
		public ProductUserId TargetUserId { readonly get; set; }

		public uint QueryId { readonly get; set; }
	}
}
