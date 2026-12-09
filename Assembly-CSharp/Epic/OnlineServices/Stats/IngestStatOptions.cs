using System;

namespace Epic.OnlineServices.Stats
{
	public struct IngestStatOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		public IngestData[] Stats { readonly get; set; }

		public ProductUserId TargetUserId { readonly get; set; }
	}
}
