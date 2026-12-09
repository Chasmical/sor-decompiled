using System;

namespace Epic.OnlineServices.UserInfo
{
	public struct QueryUserInfoOptions
	{
		public EpicAccountId LocalUserId { readonly get; set; }

		public EpicAccountId TargetUserId { readonly get; set; }
	}
}
