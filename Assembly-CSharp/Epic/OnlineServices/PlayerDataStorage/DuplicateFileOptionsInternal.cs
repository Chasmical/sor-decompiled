using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.PlayerDataStorage
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct DuplicateFileOptionsInternal : ISettable<DuplicateFileOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_SourceFilename;

		private IntPtr m_DestinationFilename;

		public ProductUserId LocalUserId
		{
			set
			{
				Helper.Set(value, ref this.m_LocalUserId);
			}
		}

		public Utf8String SourceFilename
		{
			set
			{
				Helper.Set(value, ref this.m_SourceFilename);
			}
		}

		public Utf8String DestinationFilename
		{
			set
			{
				Helper.Set(value, ref this.m_DestinationFilename);
			}
		}

		public void Set(ref DuplicateFileOptions other)
		{
			this.m_ApiVersion = 1;
			this.LocalUserId = other.LocalUserId;
			this.SourceFilename = other.SourceFilename;
			this.DestinationFilename = other.DestinationFilename;
		}

		public void Set(ref DuplicateFileOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.LocalUserId = other.Value.LocalUserId;
				this.SourceFilename = other.Value.SourceFilename;
				this.DestinationFilename = other.Value.DestinationFilename;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_LocalUserId);
			Helper.Dispose(ref this.m_SourceFilename);
			Helper.Dispose(ref this.m_DestinationFilename);
		}
	}
}
