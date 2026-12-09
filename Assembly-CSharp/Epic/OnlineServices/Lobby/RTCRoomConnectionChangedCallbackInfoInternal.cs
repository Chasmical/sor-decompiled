using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Lobby
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct RTCRoomConnectionChangedCallbackInfoInternal : ICallbackInfoInternal, IGettable<RTCRoomConnectionChangedCallbackInfo>, ISettable<RTCRoomConnectionChangedCallbackInfo>, IDisposable
	{
		private IntPtr m_ClientData;

		private IntPtr m_LobbyId;

		private IntPtr m_LocalUserId;

		private int m_IsConnected;

		private Result m_DisconnectReason;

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

		public Utf8String LobbyId
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_LobbyId, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_LobbyId);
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

		public bool IsConnected
		{
			get
			{
				bool flag;
				Helper.Get(this.m_IsConnected, out flag);
				return flag;
			}
			set
			{
				Helper.Set(value, ref this.m_IsConnected);
			}
		}

		public Result DisconnectReason
		{
			get
			{
				return this.m_DisconnectReason;
			}
			set
			{
				this.m_DisconnectReason = value;
			}
		}

		public void Set(ref RTCRoomConnectionChangedCallbackInfo other)
		{
			this.ClientData = other.ClientData;
			this.LobbyId = other.LobbyId;
			this.LocalUserId = other.LocalUserId;
			this.IsConnected = other.IsConnected;
			this.DisconnectReason = other.DisconnectReason;
		}

		public void Set(ref RTCRoomConnectionChangedCallbackInfo? other)
		{
			if (other != null)
			{
				this.ClientData = other.Value.ClientData;
				this.LobbyId = other.Value.LobbyId;
				this.LocalUserId = other.Value.LocalUserId;
				this.IsConnected = other.Value.IsConnected;
				this.DisconnectReason = other.Value.DisconnectReason;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_ClientData);
			Helper.Dispose(ref this.m_LobbyId);
			Helper.Dispose(ref this.m_LocalUserId);
		}

		public void Get(out RTCRoomConnectionChangedCallbackInfo output)
		{
			output = default(RTCRoomConnectionChangedCallbackInfo);
			output.Set(ref this);
		}
	}
}
