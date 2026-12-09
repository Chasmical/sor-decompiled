using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.PlayerDataStorage
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct WriteFileOptionsInternal : ISettable<WriteFileOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_Filename;

		private uint m_ChunkLengthBytes;

		private IntPtr m_WriteFileDataCallback;

		private IntPtr m_FileTransferProgressCallback;

		private static OnWriteFileDataCallbackInternal s_WriteFileDataCallback;

		private static OnFileTransferProgressCallbackInternal s_FileTransferProgressCallback;

		public ProductUserId LocalUserId
		{
			set
			{
				Helper.Set(value, ref this.m_LocalUserId);
			}
		}

		public Utf8String Filename
		{
			set
			{
				Helper.Set(value, ref this.m_Filename);
			}
		}

		public uint ChunkLengthBytes
		{
			set
			{
				this.m_ChunkLengthBytes = value;
			}
		}

		public static OnWriteFileDataCallbackInternal WriteFileDataCallback
		{
			get
			{
				if (WriteFileOptionsInternal.s_WriteFileDataCallback == null)
				{
					WriteFileOptionsInternal.s_WriteFileDataCallback = new OnWriteFileDataCallbackInternal(PlayerDataStorageInterface.OnWriteFileDataCallbackInternalImplementation);
				}
				return WriteFileOptionsInternal.s_WriteFileDataCallback;
			}
		}

		public static OnFileTransferProgressCallbackInternal FileTransferProgressCallback
		{
			get
			{
				if (WriteFileOptionsInternal.s_FileTransferProgressCallback == null)
				{
					WriteFileOptionsInternal.s_FileTransferProgressCallback = new OnFileTransferProgressCallbackInternal(PlayerDataStorageInterface.OnFileTransferProgressCallbackInternalImplementation);
				}
				return WriteFileOptionsInternal.s_FileTransferProgressCallback;
			}
		}

		public void Set(ref WriteFileOptions other)
		{
			this.m_ApiVersion = 2;
			this.LocalUserId = other.LocalUserId;
			this.Filename = other.Filename;
			this.ChunkLengthBytes = other.ChunkLengthBytes;
			this.m_WriteFileDataCallback = ((other.WriteFileDataCallback != null) ? Marshal.GetFunctionPointerForDelegate<OnWriteFileDataCallbackInternal>(WriteFileOptionsInternal.WriteFileDataCallback) : IntPtr.Zero);
			this.m_FileTransferProgressCallback = ((other.FileTransferProgressCallback != null) ? Marshal.GetFunctionPointerForDelegate<OnFileTransferProgressCallbackInternal>(WriteFileOptionsInternal.FileTransferProgressCallback) : IntPtr.Zero);
		}

		public void Set(ref WriteFileOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 2;
				this.LocalUserId = other.Value.LocalUserId;
				this.Filename = other.Value.Filename;
				this.ChunkLengthBytes = other.Value.ChunkLengthBytes;
				this.m_WriteFileDataCallback = ((other.Value.WriteFileDataCallback != null) ? Marshal.GetFunctionPointerForDelegate<OnWriteFileDataCallbackInternal>(WriteFileOptionsInternal.WriteFileDataCallback) : IntPtr.Zero);
				this.m_FileTransferProgressCallback = ((other.Value.FileTransferProgressCallback != null) ? Marshal.GetFunctionPointerForDelegate<OnFileTransferProgressCallbackInternal>(WriteFileOptionsInternal.FileTransferProgressCallback) : IntPtr.Zero);
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_LocalUserId);
			Helper.Dispose(ref this.m_Filename);
			Helper.Dispose(ref this.m_WriteFileDataCallback);
			Helper.Dispose(ref this.m_FileTransferProgressCallback);
		}
	}
}
