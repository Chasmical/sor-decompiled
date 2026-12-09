using System;

namespace Epic.OnlineServices.Stats
{
	public struct CopyStatByIndexOptions
	{
		public ProductUserId TargetUserId { readonly get; set; }

		public uint StatIndex { readonly get; set; }
	}
}
