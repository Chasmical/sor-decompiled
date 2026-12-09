using System;

namespace Epic.OnlineServices.UserInfo
{
	public struct GetExternalUserInfoCountOptions
	{
		public EpicAccountId LocalUserId { readonly get; set; }

		public EpicAccountId TargetUserId { readonly get; set; }
	}
}
