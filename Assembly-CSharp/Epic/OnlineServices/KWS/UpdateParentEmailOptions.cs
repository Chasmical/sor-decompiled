using System;

namespace Epic.OnlineServices.KWS
{
	public struct UpdateParentEmailOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		public Utf8String ParentEmail { readonly get; set; }
	}
}
