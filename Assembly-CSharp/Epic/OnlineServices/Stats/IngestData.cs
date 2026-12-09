using System;

namespace Epic.OnlineServices.Stats
{
	public struct IngestData
	{
		public Utf8String StatName { readonly get; set; }

		public int IngestAmount { readonly get; set; }

		internal void Set(ref IngestDataInternal other)
		{
			this.StatName = other.StatName;
			this.IngestAmount = other.IngestAmount;
		}
	}
}
