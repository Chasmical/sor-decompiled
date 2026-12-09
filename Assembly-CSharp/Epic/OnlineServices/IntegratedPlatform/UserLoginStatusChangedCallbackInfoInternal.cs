using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.IntegratedPlatform
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct UserLoginStatusChangedCallbackInfoInternal : ICallbackInfoInternal, IGettable<UserLoginStatusChangedCallbackInfo>, ISettable<UserLoginStatusChangedCallbackInfo>, IDisposable
	{
		private IntPtr m_ClientData;

		private IntPtr m_PlatformType;

		private IntPtr m_LocalPlatformUserId;

		private IntPtr m_AccountId;

		private IntPtr m_ProductUserId;

		private LoginStatus m_PreviousLoginStatus;

		private LoginStatus m_CurrentLoginStatus;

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

		public Utf8String PlatformType
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_PlatformType, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_PlatformType);
			}
		}

		public Utf8String LocalPlatformUserId
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_LocalPlatformUserId, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_LocalPlatformUserId);
			}
		}

		public EpicAccountId AccountId
		{
			get
			{
				EpicAccountId epicAccountId;
				Helper.Get<EpicAccountId>(this.m_AccountId, out epicAccountId);
				return epicAccountId;
			}
			set
			{
				Helper.Set(value, ref this.m_AccountId);
			}
		}

		public ProductUserId ProductUserId
		{
			get
			{
				ProductUserId productUserId;
				Helper.Get<ProductUserId>(this.m_ProductUserId, out productUserId);
				return productUserId;
			}
			set
			{
				Helper.Set(value, ref this.m_ProductUserId);
			}
		}

		public LoginStatus PreviousLoginStatus
		{
			get
			{
				return this.m_PreviousLoginStatus;
			}
			set
			{
				this.m_PreviousLoginStatus = value;
			}
		}

		public LoginStatus CurrentLoginStatus
		{
			get
			{
				return this.m_CurrentLoginStatus;
			}
			set
			{
				this.m_CurrentLoginStatus = value;
			}
		}

		public void Set(ref UserLoginStatusChangedCallbackInfo other)
		{
			this.ClientData = other.ClientData;
			this.PlatformType = other.PlatformType;
			this.LocalPlatformUserId = other.LocalPlatformUserId;
			this.AccountId = other.AccountId;
			this.ProductUserId = other.ProductUserId;
			this.PreviousLoginStatus = other.PreviousLoginStatus;
			this.CurrentLoginStatus = other.CurrentLoginStatus;
		}

		public void Set(ref UserLoginStatusChangedCallbackInfo? other)
		{
			if (other != null)
			{
				this.ClientData = other.Value.ClientData;
				this.PlatformType = other.Value.PlatformType;
				this.LocalPlatformUserId = other.Value.LocalPlatformUserId;
				this.AccountId = other.Value.AccountId;
				this.ProductUserId = other.Value.ProductUserId;
				this.PreviousLoginStatus = other.Value.PreviousLoginStatus;
				this.CurrentLoginStatus = other.Value.CurrentLoginStatus;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_ClientData);
			Helper.Dispose(ref this.m_PlatformType);
			Helper.Dispose(ref this.m_LocalPlatformUserId);
			Helper.Dispose(ref this.m_AccountId);
			Helper.Dispose(ref this.m_ProductUserId);
		}

		public void Get(out UserLoginStatusChangedCallbackInfo output)
		{
			output = default(UserLoginStatusChangedCallbackInfo);
			output.Set(ref this);
		}
	}
}
