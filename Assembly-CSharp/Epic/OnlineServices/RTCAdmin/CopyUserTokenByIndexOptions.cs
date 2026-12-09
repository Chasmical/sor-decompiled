using System;

namespace Epic.OnlineServices.RTCAdmin
{
	public struct CopyUserTokenByIndexOptions
	{
		public uint UserTokenIndex { readonly get; set; }

		public uint QueryId { readonly get; set; }
	}
}
