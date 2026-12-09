using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.IntegratedPlatform
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct UserPreLogoutCallbackInfoInternal : ICallbackInfoInternal, IGettable<UserPreLogoutCallbackInfo>, ISettable<UserPreLogoutCallbackInfo>, IDisposable
	{
		private IntPtr m_ClientData;

		private IntPtr m_PlatformType;

		private IntPtr m_LocalPlatformUserId;

		private IntPtr m_AccountId;

		private IntPtr m_ProductUserId;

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

		public void Set(ref UserPreLogoutCallbackInfo other)
		{
			this.ClientData = other.ClientData;
			this.PlatformType = other.PlatformType;
			this.LocalPlatformUserId = other.LocalPlatformUserId;
			this.AccountId = other.AccountId;
			this.ProductUserId = other.ProductUserId;
		}

		public void Set(ref UserPreLogoutCallbackInfo? other)
		{
			if (other != null)
			{
				this.ClientData = other.Value.ClientData;
				this.PlatformType = other.Value.PlatformType;
				this.LocalPlatformUserId = other.Value.LocalPlatformUserId;
				this.AccountId = other.Value.AccountId;
				this.ProductUserId = other.Value.ProductUserId;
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

		public void Get(out UserPreLogoutCallbackInfo output)
		{
			output = default(UserPreLogoutCallbackInfo);
			output.Set(ref this);
		}
	}
}
