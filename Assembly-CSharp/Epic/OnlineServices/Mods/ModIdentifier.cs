using System;

namespace Epic.OnlineServices.Mods
{
	public struct ModIdentifier
	{
		public Utf8String NamespaceId { readonly get; set; }

		public Utf8String ItemId { readonly get; set; }

		public Utf8String ArtifactId { readonly get; set; }

		public Utf8String Title { readonly get; set; }

		public Utf8String Version { readonly get; set; }

		internal void Set(ref ModIdentifierInternal other)
		{
			this.NamespaceId = other.NamespaceId;
			this.ItemId = other.ItemId;
			this.ArtifactId = other.ArtifactId;
			this.Title = other.Title;
			this.Version = other.Version;
		}
	}
}
