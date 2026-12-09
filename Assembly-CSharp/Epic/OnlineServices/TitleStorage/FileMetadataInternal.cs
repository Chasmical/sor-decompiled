using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.TitleStorage
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct FileMetadataInternal : IGettable<FileMetadata>, ISettable<FileMetadata>, IDisposable
	{
		private int m_ApiVersion;

		private uint m_FileSizeBytes;

		private IntPtr m_MD5Hash;

		private IntPtr m_Filename;

		private uint m_UnencryptedDataSizeBytes;

		public uint FileSizeBytes
		{
			get
			{
				return this.m_FileSizeBytes;
			}
			set
			{
				this.m_FileSizeBytes = value;
			}
		}

		public Utf8String MD5Hash
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_MD5Hash, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_MD5Hash);
			}
		}

		public Utf8String Filename
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_Filename, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_Filename);
			}
		}

		public uint UnencryptedDataSizeBytes
		{
			get
			{
				return this.m_UnencryptedDataSizeBytes;
			}
			set
			{
				this.m_UnencryptedDataSizeBytes = value;
			}
		}

		public void Set(ref FileMetadata other)
		{
			this.m_ApiVersion = 2;
			this.FileSizeBytes = other.FileSizeBytes;
			this.MD5Hash = other.MD5Hash;
			this.Filename = other.Filename;
			this.UnencryptedDataSizeBytes = other.UnencryptedDataSizeBytes;
		}

		public void Set(ref FileMetadata? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 2;
				this.FileSizeBytes = other.Value.FileSizeBytes;
				this.MD5Hash = other.Value.MD5Hash;
				this.Filename = other.Value.Filename;
				this.UnencryptedDataSizeBytes = other.Value.UnencryptedDataSizeBytes;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_MD5Hash);
			Helper.Dispose(ref this.m_Filename);
		}

		public void Get(out FileMetadata output)
		{
			output = default(FileMetadata);
			output.Set(ref this);
		}
	}
}
