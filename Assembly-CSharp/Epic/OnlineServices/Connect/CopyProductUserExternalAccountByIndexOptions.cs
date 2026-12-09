using System;

namespace Epic.OnlineServices.Connect
{
	public struct CopyProductUserExternalAccountByIndexOptions
	{
		public ProductUserId TargetUserId { readonly get; set; }

		public uint ExternalAccountInfoIndex { readonly get; set; }
	}
}
