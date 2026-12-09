using System;

namespace Epic.OnlineServices.UserInfo
{
	public struct CopyBestDisplayNameOptions
	{
		public EpicAccountId LocalUserId { readonly get; set; }

		public EpicAccountId TargetUserId { readonly get; set; }
	}
}
