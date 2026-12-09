using System;

namespace Epic.OnlineServices.Sanctions
{
	public struct GetPlayerSanctionCountOptions
	{
		public ProductUserId TargetUserId { readonly get; set; }
	}
}
