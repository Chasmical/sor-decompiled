using System;

namespace Epic.OnlineServices.Auth
{
	public struct QueryIdTokenOptions
	{
		public EpicAccountId LocalUserId { readonly get; set; }

		public EpicAccountId TargetAccountId { readonly get; set; }
	}
}
