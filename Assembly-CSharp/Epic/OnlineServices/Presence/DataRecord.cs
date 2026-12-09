using System;

namespace Epic.OnlineServices.Presence
{
	public struct DataRecord
	{
		public Utf8String Key { readonly get; set; }

		public Utf8String Value { readonly get; set; }

		internal void Set(ref DataRecordInternal other)
		{
			this.Key = other.Key;
			this.Value = other.Value;
		}
	}
}
