using System;

namespace Epic.OnlineServices.Sanctions
{
	public struct QueryActivePlayerSanctionsOptions
	{
		public ProductUserId TargetUserId { readonly get; set; }

		public ProductUserId LocalUserId { readonly get; set; }
	}
}
