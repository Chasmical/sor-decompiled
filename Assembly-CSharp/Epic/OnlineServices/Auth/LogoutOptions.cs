using System;

namespace Epic.OnlineServices.Auth
{
	public struct LogoutOptions
	{
		public EpicAccountId LocalUserId { readonly get; set; }
	}
}
