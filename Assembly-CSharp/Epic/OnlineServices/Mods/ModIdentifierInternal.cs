using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Mods
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct ModIdentifierInternal : IGettable<ModIdentifier>, ISettable<ModIdentifier>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_NamespaceId;

		private IntPtr m_ItemId;

		private IntPtr m_ArtifactId;

		private IntPtr m_Title;

		private IntPtr m_Version;

		public Utf8String NamespaceId
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_NamespaceId, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_NamespaceId);
			}
		}

		public Utf8String ItemId
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_ItemId, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_ItemId);
			}
		}

		public Utf8String ArtifactId
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_ArtifactId, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_ArtifactId);
			}
		}

		public Utf8String Title
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_Title, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_Title);
			}
		}

		public Utf8String Version
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_Version, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_Version);
			}
		}

		public void Set(ref ModIdentifier other)
		{
			this.m_ApiVersion = 1;
			this.NamespaceId = other.NamespaceId;
			this.ItemId = other.ItemId;
			this.ArtifactId = other.ArtifactId;
			this.Title = other.Title;
			this.Version = other.Version;
		}

		public void Set(ref ModIdentifier? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.NamespaceId = other.Value.NamespaceId;
				this.ItemId = other.Value.ItemId;
				this.ArtifactId = other.Value.ArtifactId;
				this.Title = other.Value.Title;
				this.Version = other.Value.Version;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_NamespaceId);
			Helper.Dispose(ref this.m_ItemId);
			Helper.Dispose(ref this.m_ArtifactId);
			Helper.Dispose(ref this.m_Title);
			Helper.Dispose(ref this.m_Version);
		}

		public void Get(out ModIdentifier output)
		{
			output = default(ModIdentifier);
			output.Set(ref this);
		}
	}
}
