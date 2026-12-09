using System;

namespace Epic.OnlineServices.Presence
{
	public struct PresenceModificationDataRecordId
	{
		public Utf8String Key { readonly get; set; }

		internal void Set(ref PresenceModificationDataRecordIdInternal other)
		{
			this.Key = other.Key;
		}
	}
}
