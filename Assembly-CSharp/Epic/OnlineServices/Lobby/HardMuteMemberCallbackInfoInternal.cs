using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Lobby
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct HardMuteMemberCallbackInfoInternal : ICallbackInfoInternal, IGettable<HardMuteMemberCallbackInfo>, ISettable<HardMuteMemberCallbackInfo>, IDisposable
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_LobbyId;

		private IntPtr m_TargetUserId;

		public Result ResultCode
		{
			get
			{
				return this.m_ResultCode;
			}
			set
			{
				this.m_ResultCode = value;
			}
		}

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

		public void Set(ref HardMuteMemberCallbackInfo other)
		{
			this.ResultCode = other.ResultCode;
			this.ClientData = other.ClientData;
			this.LobbyId = other.LobbyId;
			this.TargetUserId = other.TargetUserId;
		}

		public void Set(ref HardMuteMemberCallbackInfo? other)
		{
			if (other != null)
			{
				this.ResultCode = other.Value.ResultCode;
				this.ClientData = other.Value.ClientData;
				this.LobbyId = other.Value.LobbyId;
				this.TargetUserId = other.Value.TargetUserId;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_ClientData);
			Helper.Dispose(ref this.m_LobbyId);
			Helper.Dispose(ref this.m_TargetUserId);
		}

		public void Get(out HardMuteMemberCallbackInfo output)
		{
			output = default(HardMuteMemberCallbackInfo);
			output.Set(ref this);
		}
	}
}
