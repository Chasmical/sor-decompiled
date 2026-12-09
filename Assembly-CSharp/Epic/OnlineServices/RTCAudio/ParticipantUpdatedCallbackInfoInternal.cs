using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.RTCAudio
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct ParticipantUpdatedCallbackInfoInternal : ICallbackInfoInternal, IGettable<ParticipantUpdatedCallbackInfo>, ISettable<ParticipantUpdatedCallbackInfo>, IDisposable
	{
		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		private IntPtr m_RoomName;

		private IntPtr m_ParticipantId;

		private int m_Speaking;

		private RTCAudioStatus m_AudioStatus;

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

		public bool Speaking
		{
			get
			{
				bool flag;
				Helper.Get(this.m_Speaking, out flag);
				return flag;
			}
			set
			{
				Helper.Set(value, ref this.m_Speaking);
			}
		}

		public RTCAudioStatus AudioStatus
		{
			get
			{
				return this.m_AudioStatus;
			}
			set
			{
				this.m_AudioStatus = value;
			}
		}

		public void Set(ref ParticipantUpdatedCallbackInfo other)
		{
			this.ClientData = other.ClientData;
			this.LocalUserId = other.LocalUserId;
			this.RoomName = other.RoomName;
			this.ParticipantId = other.ParticipantId;
			this.Speaking = other.Speaking;
			this.AudioStatus = other.AudioStatus;
		}

		public void Set(ref ParticipantUpdatedCallbackInfo? other)
		{
			if (other != null)
			{
				this.ClientData = other.Value.ClientData;
				this.LocalUserId = other.Value.LocalUserId;
				this.RoomName = other.Value.RoomName;
				this.ParticipantId = other.Value.ParticipantId;
				this.Speaking = other.Value.Speaking;
				this.AudioStatus = other.Value.AudioStatus;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_ClientData);
			Helper.Dispose(ref this.m_LocalUserId);
			Helper.Dispose(ref this.m_RoomName);
			Helper.Dispose(ref this.m_ParticipantId);
		}

		public void Get(out ParticipantUpdatedCallbackInfo output)
		{
			output = default(ParticipantUpdatedCallbackInfo);
			output.Set(ref this);
		}
	}
}
