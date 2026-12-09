using System;

namespace Epic.OnlineServices.KWS
{
	public struct CopyPermissionByIndexOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		public uint Index { readonly get; set; }
	}
}
