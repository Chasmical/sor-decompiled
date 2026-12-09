using System;

namespace Epic.OnlineServices.UI
{
	public struct AcknowledgeEventIdOptions
	{
		public ulong UiEventId { readonly get; set; }

		public Result Result { readonly get; set; }
	}
}
