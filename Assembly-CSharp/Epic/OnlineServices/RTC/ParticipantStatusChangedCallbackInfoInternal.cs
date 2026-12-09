using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.RTC
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct ParticipantStatusChangedCallbackInfoInternal : ICallbackInfoInternal, IGettable<ParticipantStatusChangedCallbackInfo>, ISettable<ParticipantStatusChangedCallbackInfo>, IDisposable
	{
		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		private IntPtr m_RoomName;

		private IntPtr m_ParticipantId;

		private RTCParticipantStatus m_ParticipantStatus;

		private uint m_ParticipantMetadataCount;

		private IntPtr m_ParticipantMetadata;

		private int m_ParticipantInBlocklist;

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

		public RTCParticipantStatus ParticipantStatus
		{
			get
			{
				return this.m_ParticipantStatus;
			}
			set
			{
				this.m_ParticipantStatus = value;
			}
		}

		public ParticipantMetadata[] ParticipantMetadata
		{
			get
			{
				ParticipantMetadata[] array;
				Helper.Get<ParticipantMetadataInternal, ParticipantMetadata>(this.m_ParticipantMetadata, out array, this.m_ParticipantMetadataCount);
				return array;
			}
			set
			{
				Helper.Set<ParticipantMetadata, ParticipantMetadataInternal>(ref value, ref this.m_ParticipantMetadata, out this.m_ParticipantMetadataCount);
			}
		}

		public bool ParticipantInBlocklist
		{
			get
			{
				bool flag;
				Helper.Get(this.m_ParticipantInBlocklist, out flag);
				return flag;
			}
			set
			{
				Helper.Set(value, ref this.m_ParticipantInBlocklist);
			}
		}

		public void Set(ref ParticipantStatusChangedCallbackInfo other)
		{
			this.ClientData = other.ClientData;
			this.LocalUserId = other.LocalUserId;
			this.RoomName = other.RoomName;
			this.ParticipantId = other.ParticipantId;
			this.ParticipantStatus = other.ParticipantStatus;
			this.ParticipantMetadata = other.ParticipantMetadata;
			this.ParticipantInBlocklist = other.ParticipantInBlocklist;
		}

		public void Set(ref ParticipantStatusChangedCallbackInfo? other)
		{
			if (other != null)
			{
				this.ClientData = other.Value.ClientData;
				this.LocalUserId = other.Value.LocalUserId;
				this.RoomName = other.Value.RoomName;
				this.ParticipantId = other.Value.ParticipantId;
				this.ParticipantStatus = other.Value.ParticipantStatus;
				this.ParticipantMetadata = other.Value.ParticipantMetadata;
				this.ParticipantInBlocklist = other.Value.ParticipantInBlocklist;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_ClientData);
			Helper.Dispose(ref this.m_LocalUserId);
			Helper.Dispose(ref this.m_RoomName);
			Helper.Dispose(ref this.m_ParticipantId);
			Helper.Dispose(ref this.m_ParticipantMetadata);
		}

		public void Get(out ParticipantStatusChangedCallbackInfo output)
		{
			output = default(ParticipantStatusChangedCallbackInfo);
			output.Set(ref this);
		}
	}
}
