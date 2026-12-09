using System;

namespace Epic.OnlineServices.Presence
{
	public struct Info
	{
		public Status Status { readonly get; set; }

		public EpicAccountId UserId { readonly get; set; }

		public Utf8String ProductId { readonly get; set; }

		public Utf8String ProductVersion { readonly get; set; }

		public Utf8String Platform { readonly get; set; }

		public Utf8String RichText { readonly get; set; }

		public DataRecord[] Records { readonly get; set; }

		public Utf8String ProductName { readonly get; set; }

		public Utf8String IntegratedPlatform { readonly get; set; }

		internal void Set(ref InfoInternal other)
		{
			this.Status = other.Status;
			this.UserId = other.UserId;
			this.ProductId = other.ProductId;
			this.ProductVersion = other.ProductVersion;
			this.Platform = other.Platform;
			this.RichText = other.RichText;
			this.Records = other.Records;
			this.ProductName = other.ProductName;
			this.IntegratedPlatform = other.IntegratedPlatform;
		}
	}
}
