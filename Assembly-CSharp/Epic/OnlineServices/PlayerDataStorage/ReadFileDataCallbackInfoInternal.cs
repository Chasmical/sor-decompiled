using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.PlayerDataStorage
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct ReadFileDataCallbackInfoInternal : ICallbackInfoInternal, IGettable<ReadFileDataCallbackInfo>, ISettable<ReadFileDataCallbackInfo>, IDisposable
	{
		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		private IntPtr m_Filename;

		private uint m_TotalFileSizeBytes;

		private int m_IsLastChunk;

		private uint m_DataChunkLengthBytes;

		private IntPtr m_DataChunk;

		public object ClientData
		{
			get
			{
				object obj;
				Helper.Get(this.m_ClientData, out obj);
				return obj;
			}
			set
			{
				Helper.Set(value, ref this.m_ClientData);
			}
		}

		public IntPtr ClientDataAddress
		{
			get
			{
				return this.m_ClientData;
			}
		}

		public ProductUserId LocalUserId
		{
			get
			{
				ProductUserId productUserId;
				Helper.Get<ProductUserId>(this.m_LocalUserId, out productUserId);
				return productUserId;
			}
			set
			{
				Helper.Set(value, ref this.m_LocalUserId);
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

		public uint TotalFileSizeBytes
		{
			get
			{
				return this.m_TotalFileSizeBytes;
			}
			set
			{
				this.m_TotalFileSizeBytes = value;
			}
		}

		public bool IsLastChunk
		{
			get
			{
				bool flag;
				Helper.Get(this.m_IsLastChunk, out flag);
				return flag;
			}
			set
			{
				Helper.Set(value, ref this.m_IsLastChunk);
			}
		}

		public ArraySegment<byte> DataChunk
		{
			get
			{
				ArraySegment<byte> arraySegment;
				Helper.Get(this.m_DataChunk, out arraySegment, this.m_DataChunkLengthBytes);
				return arraySegment;
			}
			set
			{
				Helper.Set(value, ref this.m_DataChunk, out this.m_DataChunkLengthBytes);
			}
		}

		public void Set(ref ReadFileDataCallbackInfo other)
		{
			this.ClientData = other.ClientData;
			this.LocalUserId = other.LocalUserId;
			this.Filename = other.Filename;
			this.TotalFileSizeBytes = other.TotalFileSizeBytes;
			this.IsLastChunk = other.IsLastChunk;
			this.DataChunk = other.DataChunk;
		}

		public void Set(ref ReadFileDataCallbackInfo? other)
		{
			if (other != null)
			{
				this.ClientData = other.Value.ClientData;
				this.LocalUserId = other.Value.LocalUserId;
				this.Filename = other.Value.Filename;
				this.TotalFileSizeBytes = other.Value.TotalFileSizeBytes;
				this.IsLastChunk = other.Value.IsLastChunk;
				this.DataChunk = other.Value.DataChunk;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_ClientData);
			Helper.Dispose(ref this.m_LocalUserId);
			Helper.Dispose(ref this.m_Filename);
			Helper.Dispose(ref this.m_DataChunk);
		}

		public void Get(out ReadFileDataCallbackInfo output)
		{
			output = default(ReadFileDataCallbackInfo);
			output.Set(ref this);
		}
	}
}
