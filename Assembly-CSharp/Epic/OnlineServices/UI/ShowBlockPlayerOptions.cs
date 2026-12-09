using System;

namespace Epic.OnlineServices.UI
{
	public struct ShowBlockPlayerOptions
	{
		public EpicAccountId LocalUserId { readonly get; set; }

		public EpicAccountId TargetUserId { readonly get; set; }
	}
}
