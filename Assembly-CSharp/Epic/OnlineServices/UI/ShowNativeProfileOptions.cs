using System;

namespace Epic.OnlineServices.UI
{
	public struct ShowNativeProfileOptions
	{
		public EpicAccountId LocalUserId { readonly get; set; }

		public EpicAccountId TargetUserId { readonly get; set; }
	}
}
