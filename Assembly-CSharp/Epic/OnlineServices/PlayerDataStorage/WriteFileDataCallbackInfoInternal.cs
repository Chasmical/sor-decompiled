using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.PlayerDataStorage
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct WriteFileDataCallbackInfoInternal : ICallbackInfoInternal, IGettable<WriteFileDataCallbackInfo>, ISettable<WriteFileDataCallbackInfo>, IDisposable
	{
		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		private IntPtr m_Filename;

		private uint m_DataBufferLengthBytes;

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

		public uint DataBufferLengthBytes
		{
			get
			{
				return this.m_DataBufferLengthBytes;
			}
			set
			{
				this.m_DataBufferLengthBytes = value;
			}
		}

		public void Set(ref WriteFileDataCallbackInfo other)
		{
			this.ClientData = other.ClientData;
			this.LocalUserId = other.LocalUserId;
			this.Filename = other.Filename;
			this.DataBufferLengthBytes = other.DataBufferLengthBytes;
		}

		public void Set(ref WriteFileDataCallbackInfo? other)
		{
			if (other != null)
			{
				this.ClientData = other.Value.ClientData;
				this.LocalUserId = other.Value.LocalUserId;
				this.Filename = other.Value.Filename;
				this.DataBufferLengthBytes = other.Value.DataBufferLengthBytes;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_ClientData);
			Helper.Dispose(ref this.m_LocalUserId);
			Helper.Dispose(ref this.m_Filename);
		}

		public void Get(out WriteFileDataCallbackInfo output)
		{
			output = default(WriteFileDataCallbackInfo);
			output.Set(ref this);
		}
	}
}
