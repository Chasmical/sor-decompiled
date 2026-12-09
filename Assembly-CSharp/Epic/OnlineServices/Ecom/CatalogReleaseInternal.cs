using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Ecom
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct CatalogReleaseInternal : IGettable<CatalogRelease>, ISettable<CatalogRelease>, IDisposable
	{
		private int m_ApiVersion;

		private uint m_CompatibleAppIdCount;

		private IntPtr m_CompatibleAppIds;

		private uint m_CompatiblePlatformCount;

		private IntPtr m_CompatiblePlatforms;

		private IntPtr m_ReleaseNote;

		public Utf8String[] CompatibleAppIds
		{
			get
			{
				Utf8String[] array;
				Helper.Get<Utf8String>(this.m_CompatibleAppIds, out array, this.m_CompatibleAppIdCount, true);
				return array;
			}
			set
			{
				Helper.Set<Utf8String>(value, ref this.m_CompatibleAppIds, true, out this.m_CompatibleAppIdCount);
			}
		}

		public Utf8String[] CompatiblePlatforms
		{
			get
			{
				Utf8String[] array;
				Helper.Get<Utf8String>(this.m_CompatiblePlatforms, out array, this.m_CompatiblePlatformCount, true);
				return array;
			}
			set
			{
				Helper.Set<Utf8String>(value, ref this.m_CompatiblePlatforms, true, out this.m_CompatiblePlatformCount);
			}
		}

		public Utf8String ReleaseNote
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_ReleaseNote, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_ReleaseNote);
			}
		}

		public void Set(ref CatalogRelease other)
		{
			this.m_ApiVersion = 1;
			this.CompatibleAppIds = other.CompatibleAppIds;
			this.CompatiblePlatforms = other.CompatiblePlatforms;
			this.ReleaseNote = other.ReleaseNote;
		}

		public void Set(ref CatalogRelease? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.CompatibleAppIds = other.Value.CompatibleAppIds;
				this.CompatiblePlatforms = other.Value.CompatiblePlatforms;
				this.ReleaseNote = other.Value.ReleaseNote;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_CompatibleAppIds);
			Helper.Dispose(ref this.m_CompatiblePlatforms);
			Helper.Dispose(ref this.m_ReleaseNote);
		}

		public void Get(out CatalogRelease output)
		{
			output = default(CatalogRelease);
			output.Set(ref this);
		}
	}
}
