using System;

namespace Epic.OnlineServices.Sanctions
{
	public struct CopyPlayerSanctionByIndexOptions
	{
		public ProductUserId TargetUserId { readonly get; set; }

		public uint SanctionIndex { readonly get; set; }
	}
}
