using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Lobby
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct LobbyMemberStatusReceivedCallbackInfoInternal : ICallbackInfoInternal, IGettable<LobbyMemberStatusReceivedCallbackInfo>, ISettable<LobbyMemberStatusReceivedCallbackInfo>, IDisposable
	{
		private IntPtr m_ClientData;

		private IntPtr m_LobbyId;

		private IntPtr m_TargetUserId;

		private LobbyMemberStatus m_CurrentStatus;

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

		public ProductUserId TargetUserId
		{
			get
			{
				ProductUserId productUserId;
				Helper.Get<ProductUserId>(this.m_TargetUserId, out productUserId);
				return productUserId;
			}
			set
			{
				Helper.Set(value, ref this.m_TargetUserId);
			}
		}

		public LobbyMemberStatus CurrentStatus
		{
			get
			{
				return this.m_CurrentStatus;
			}
			set
			{
				this.m_CurrentStatus = value;
			}
		}

		public void Set(ref LobbyMemberStatusReceivedCallbackInfo other)
		{
			this.ClientData = other.ClientData;
			this.LobbyId = other.LobbyId;
			this.TargetUserId = other.TargetUserId;
			this.CurrentStatus = other.CurrentStatus;
		}

		public void Set(ref LobbyMemberStatusReceivedCallbackInfo? other)
		{
			if (other != null)
			{
				this.ClientData = other.Value.ClientData;
				this.LobbyId = other.Value.LobbyId;
				this.TargetUserId = other.Value.TargetUserId;
				this.CurrentStatus = other.Value.CurrentStatus;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_ClientData);
			Helper.Dispose(ref this.m_LobbyId);
			Helper.Dispose(ref this.m_TargetUserId);
		}

		public void Get(out LobbyMemberStatusReceivedCallbackInfo output)
		{
			output = default(LobbyMemberStatusReceivedCallbackInfo);
			output.Set(ref this);
		}
	}
}
