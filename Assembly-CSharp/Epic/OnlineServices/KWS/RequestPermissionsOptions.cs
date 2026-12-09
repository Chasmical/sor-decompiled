using System;

namespace Epic.OnlineServices.KWS
{
	public struct RequestPermissionsOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		public Utf8String[] PermissionKeys { readonly get; set; }
	}
}
