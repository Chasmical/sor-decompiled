using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.RTCData
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct DataReceivedCallbackInfoInternal : ICallbackInfoInternal, IGettable<DataReceivedCallbackInfo>, ISettable<DataReceivedCallbackInfo>, IDisposable
	{
		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		private IntPtr m_RoomName;

		private uint m_DataLengthBytes;

		private IntPtr m_Data;

		private IntPtr m_ParticipantId;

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

		public Utf8String RoomName
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_RoomName, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_RoomName);
			}
		}

		public ArraySegment<byte> Data
		{
			get
			{
				ArraySegment<byte> arraySegment;
				Helper.Get(this.m_Data, out arraySegment, this.m_DataLengthBytes);
				return arraySegment;
			}
			set
			{
				Helper.Set(value, ref this.m_Data, out this.m_DataLengthBytes);
			}
		}

		public ProductUserId ParticipantId
		{
			get
			{
				ProductUserId productUserId;
				Helper.Get<ProductUserId>(this.m_ParticipantId, out productUserId);
				return productUserId;
			}
			set
			{
				Helper.Set(value, ref this.m_ParticipantId);
			}
		}

		public void Set(ref DataReceivedCallbackInfo other)
		{
			this.ClientData = other.ClientData;
			this.LocalUserId = other.LocalUserId;
			this.RoomName = other.RoomName;
			this.Data = other.Data;
			this.ParticipantId = other.ParticipantId;
		}

		public void Set(ref DataReceivedCallbackInfo? other)
		{
			if (other != null)
			{
				this.ClientData = other.Value.ClientData;
				this.LocalUserId = other.Value.LocalUserId;
				this.RoomName = other.Value.RoomName;
				this.Data = other.Value.Data;
				this.ParticipantId = other.Value.ParticipantId;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_ClientData);
			Helper.Dispose(ref this.m_LocalUserId);
			Helper.Dispose(ref this.m_RoomName);
			Helper.Dispose(ref this.m_Data);
			Helper.Dispose(ref this.m_ParticipantId);
		}

		public void Get(out DataReceivedCallbackInfo output)
		{
			output = default(DataReceivedCallbackInfo);
			output.Set(ref this);
		}
	}
}
