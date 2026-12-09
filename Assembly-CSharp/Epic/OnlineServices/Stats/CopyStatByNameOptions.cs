using System;

namespace Epic.OnlineServices.Stats
{
	public struct CopyStatByNameOptions
	{
		public ProductUserId TargetUserId { readonly get; set; }

		public Utf8String Name { readonly get; set; }
	}
}
