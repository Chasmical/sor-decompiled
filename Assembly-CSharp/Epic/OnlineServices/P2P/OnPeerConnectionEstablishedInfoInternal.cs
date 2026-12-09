using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.P2P
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct OnPeerConnectionEstablishedInfoInternal : ICallbackInfoInternal, IGettable<OnPeerConnectionEstablishedInfo>, ISettable<OnPeerConnectionEstablishedInfo>, IDisposable
	{
		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		private IntPtr m_RemoteUserId;

		private IntPtr m_SocketId;

		private ConnectionEstablishedType m_ConnectionType;

		private NetworkConnectionType m_NetworkType;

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

		public ProductUserId RemoteUserId
		{
			get
			{
				ProductUserId productUserId;
				Helper.Get<ProductUserId>(this.m_RemoteUserId, out productUserId);
				return productUserId;
			}
			set
			{
				Helper.Set(value, ref this.m_RemoteUserId);
			}
		}

		public SocketId? SocketId
		{
			get
			{
				SocketId? socketId;
				Helper.Get<SocketIdInternal, SocketId>(this.m_SocketId, out socketId);
				return socketId;
			}
			set
			{
				Helper.Set<SocketId, SocketIdInternal>(ref value, ref this.m_SocketId);
			}
		}

		public ConnectionEstablishedType ConnectionType
		{
			get
			{
				return this.m_ConnectionType;
			}
			set
			{
				this.m_ConnectionType = value;
			}
		}

		public NetworkConnectionType NetworkType
		{
			get
			{
				return this.m_NetworkType;
			}
			set
			{
				this.m_NetworkType = value;
			}
		}

		public void Set(ref OnPeerConnectionEstablishedInfo other)
		{
			this.ClientData = other.ClientData;
			this.LocalUserId = other.LocalUserId;
			this.RemoteUserId = other.RemoteUserId;
			this.SocketId = other.SocketId;
			this.ConnectionType = other.ConnectionType;
			this.NetworkType = other.NetworkType;
		}

		public void Set(ref OnPeerConnectionEstablishedInfo? other)
		{
			if (other != null)
			{
				this.ClientData = other.Value.ClientData;
				this.LocalUserId = other.Value.LocalUserId;
				this.RemoteUserId = other.Value.RemoteUserId;
				this.SocketId = other.Value.SocketId;
				this.ConnectionType = other.Value.ConnectionType;
				this.NetworkType = other.Value.NetworkType;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_ClientData);
			Helper.Dispose(ref this.m_LocalUserId);
			Helper.Dispose(ref this.m_RemoteUserId);
			Helper.Dispose(ref this.m_SocketId);
		}

		public void Get(out OnPeerConnectionEstablishedInfo output)
		{
			output = default(OnPeerConnectionEstablishedInfo);
			output.Set(ref this);
		}
	}
}
