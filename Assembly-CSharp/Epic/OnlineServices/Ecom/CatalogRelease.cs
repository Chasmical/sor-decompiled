using System;

namespace Epic.OnlineServices.Ecom
{
	public struct CatalogRelease
	{
		public Utf8String[] CompatibleAppIds { readonly get; set; }

		public Utf8String[] CompatiblePlatforms { readonly get; set; }

		public Utf8String ReleaseNote { readonly get; set; }

		internal void Set(ref CatalogReleaseInternal other)
		{
			this.CompatibleAppIds = other.CompatibleAppIds;
			this.CompatiblePlatforms = other.CompatiblePlatforms;
			this.ReleaseNote = other.ReleaseNote;
		}
	}
}
