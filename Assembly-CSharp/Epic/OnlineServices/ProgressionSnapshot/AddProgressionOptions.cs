using System;

namespace Epic.OnlineServices.ProgressionSnapshot
{
	public struct AddProgressionOptions
	{
		public uint SnapshotId { readonly get; set; }

		public Utf8String Key { readonly get; set; }

		public Utf8String Value { readonly get; set; }
	}
}
