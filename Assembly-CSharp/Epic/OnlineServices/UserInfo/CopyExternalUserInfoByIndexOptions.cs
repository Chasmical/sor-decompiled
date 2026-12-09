using System;

namespace Epic.OnlineServices.UserInfo
{
	public struct CopyExternalUserInfoByIndexOptions
	{
		public EpicAccountId LocalUserId { readonly get; set; }

		public EpicAccountId TargetUserId { readonly get; set; }

		public uint Index { readonly get; set; }
	}
}
