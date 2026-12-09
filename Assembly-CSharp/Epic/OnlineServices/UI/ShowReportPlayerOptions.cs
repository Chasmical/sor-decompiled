using System;

namespace Epic.OnlineServices.UI
{
	public struct ShowReportPlayerOptions
	{
		public EpicAccountId LocalUserId { readonly get; set; }

		public EpicAccountId TargetUserId { readonly get; set; }
	}
}
