using System;

namespace Epic.OnlineServices.UserInfo
{
	public struct CopyBestDisplayNameWithPlatformOptions
	{
		public EpicAccountId LocalUserId { readonly get; set; }

		public EpicAccountId TargetUserId { readonly get; set; }

		public uint TargetPlatformType { readonly get; set; }
	}
}
