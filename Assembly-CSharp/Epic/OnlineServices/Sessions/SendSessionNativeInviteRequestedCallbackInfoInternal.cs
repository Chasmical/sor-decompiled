using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Sessions
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct SendSessionNativeInviteRequestedCallbackInfoInternal : ICallbackInfoInternal, IGettable<SendSessionNativeInviteRequestedCallbackInfo>, ISettable<SendSessionNativeInviteRequestedCallbackInfo>, IDisposable
	{
		private IntPtr m_ClientData;

		private ulong m_UiEventId;

		private IntPtr m_LocalUserId;

		private IntPtr m_TargetNativeAccountType;

		private IntPtr m_TargetUserNativeAccountId;

		private IntPtr m_SessionId;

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

		public ulong UiEventId
		{
			get
			{
				return this.m_UiEventId;
			}
			set
			{
				this.m_UiEventId = value;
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

		public Utf8String TargetNativeAccountType
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_TargetNativeAccountType, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_TargetNativeAccountType);
			}
		}

		public Utf8String TargetUserNativeAccountId
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_TargetUserNativeAccountId, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_TargetUserNativeAccountId);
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

		public void Set(ref SendSessionNativeInviteRequestedCallbackInfo other)
		{
			this.ClientData = other.ClientData;
			this.UiEventId = other.UiEventId;
			this.LocalUserId = other.LocalUserId;
			this.TargetNativeAccountType = other.TargetNativeAccountType;
			this.TargetUserNativeAccountId = other.TargetUserNativeAccountId;
			this.SessionId = other.SessionId;
		}

		public void Set(ref SendSessionNativeInviteRequestedCallbackInfo? other)
		{
			if (other != null)
			{
				this.ClientData = other.Value.ClientData;
				this.UiEventId = other.Value.UiEventId;
				this.LocalUserId = other.Value.LocalUserId;
				this.TargetNativeAccountType = other.Value.TargetNativeAccountType;
				this.TargetUserNativeAccountId = other.Value.TargetUserNativeAccountId;
				this.SessionId = other.Value.SessionId;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_ClientData);
			Helper.Dispose(ref this.m_LocalUserId);
			Helper.Dispose(ref this.m_TargetNativeAccountType);
			Helper.Dispose(ref this.m_TargetUserNativeAccountId);
			Helper.Dispose(ref this.m_SessionId);
		}

		public void Get(out SendSessionNativeInviteRequestedCallbackInfo output)
		{
			output = default(SendSessionNativeInviteRequestedCallbackInfo);
			output.Set(ref this);
		}
	}
}
