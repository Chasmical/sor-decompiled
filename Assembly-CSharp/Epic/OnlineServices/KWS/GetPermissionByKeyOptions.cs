using System;

namespace Epic.OnlineServices.KWS
{
	public struct GetPermissionByKeyOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		public Utf8String Key { readonly get; set; }
	}
}
