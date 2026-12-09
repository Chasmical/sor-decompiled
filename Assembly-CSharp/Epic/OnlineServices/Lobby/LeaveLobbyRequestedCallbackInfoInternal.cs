using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Lobby
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct LeaveLobbyRequestedCallbackInfoInternal : ICallbackInfoInternal, IGettable<LeaveLobbyRequestedCallbackInfo>, ISettable<LeaveLobbyRequestedCallbackInfo>, IDisposable
	{
		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		private IntPtr m_LobbyId;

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

		public void Set(ref LeaveLobbyRequestedCallbackInfo other)
		{
			this.ClientData = other.ClientData;
			this.LocalUserId = other.LocalUserId;
			this.LobbyId = other.LobbyId;
		}

		public void Set(ref LeaveLobbyRequestedCallbackInfo? other)
		{
			if (other != null)
			{
				this.ClientData = other.Value.ClientData;
				this.LocalUserId = other.Value.LocalUserId;
				this.LobbyId = other.Value.LobbyId;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_ClientData);
			Helper.Dispose(ref this.m_LocalUserId);
			Helper.Dispose(ref this.m_LobbyId);
		}

		public void Get(out LeaveLobbyRequestedCallbackInfo output)
		{
			output = default(LeaveLobbyRequestedCallbackInfo);
			output.Set(ref this);
		}
	}
}
