using System;

namespace Epic.OnlineServices.RTC
{
	public struct ParticipantMetadata
	{
		public Utf8String Key { readonly get; set; }

		public Utf8String Value { readonly get; set; }

		internal void Set(ref ParticipantMetadataInternal other)
		{
			this.Key = other.Key;
			this.Value = other.Value;
		}
	}
}
