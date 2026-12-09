using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Sessions
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct SessionInviteAcceptedCallbackInfoInternal : ICallbackInfoInternal, IGettable<SessionInviteAcceptedCallbackInfo>, ISettable<SessionInviteAcceptedCallbackInfo>, IDisposable
	{
		private IntPtr m_ClientData;

		private IntPtr m_SessionId;

		private IntPtr m_LocalUserId;

		private IntPtr m_TargetUserId;

		private IntPtr m_InviteId;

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

		public Utf8String SessionId
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_SessionId, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_SessionId);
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

		public Utf8String InviteId
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_InviteId, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_InviteId);
			}
		}

		public void Set(ref SessionInviteAcceptedCallbackInfo other)
		{
			this.ClientData = other.ClientData;
			this.SessionId = other.SessionId;
			this.LocalUserId = other.LocalUserId;
			this.TargetUserId = other.TargetUserId;
			this.InviteId = other.InviteId;
		}

		public void Set(ref SessionInviteAcceptedCallbackInfo? other)
		{
			if (other != null)
			{
				this.ClientData = other.Value.ClientData;
				this.SessionId = other.Value.SessionId;
				this.LocalUserId = other.Value.LocalUserId;
				this.TargetUserId = other.Value.TargetUserId;
				this.InviteId = other.Value.InviteId;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_ClientData);
			Helper.Dispose(ref this.m_SessionId);
			Helper.Dispose(ref this.m_LocalUserId);
			Helper.Dispose(ref this.m_TargetUserId);
			Helper.Dispose(ref this.m_InviteId);
		}

		public void Get(out SessionInviteAcceptedCallbackInfo output)
		{
			output = default(SessionInviteAcceptedCallbackInfo);
			output.Set(ref this);
		}
	}
}
