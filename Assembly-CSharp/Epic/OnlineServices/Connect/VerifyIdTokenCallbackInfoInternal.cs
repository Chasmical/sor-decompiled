using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Connect
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct VerifyIdTokenCallbackInfoInternal : ICallbackInfoInternal, IGettable<VerifyIdTokenCallbackInfo>, ISettable<VerifyIdTokenCallbackInfo>, IDisposable
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_ProductUserId;

		private int m_IsAccountInfoPresent;

		private ExternalAccountType m_AccountIdType;

		private IntPtr m_AccountId;

		private IntPtr m_Platform;

		private IntPtr m_DeviceType;

		private IntPtr m_ClientId;

		private IntPtr m_ProductId;

		private IntPtr m_SandboxId;

		private IntPtr m_DeploymentId;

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

		public bool IsAccountInfoPresent
		{
			get
			{
				bool flag;
				Helper.Get(this.m_IsAccountInfoPresent, out flag);
				return flag;
			}
			set
			{
				Helper.Set(value, ref this.m_IsAccountInfoPresent);
			}
		}

		public ExternalAccountType AccountIdType
		{
			get
			{
				return this.m_AccountIdType;
			}
			set
			{
				this.m_AccountIdType = value;
			}
		}

		public Utf8String AccountId
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_AccountId, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_AccountId);
			}
		}

		public Utf8String Platform
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_Platform, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_Platform);
			}
		}

		public Utf8String DeviceType
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_DeviceType, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_DeviceType);
			}
		}

		public Utf8String ClientId
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_ClientId, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_ClientId);
			}
		}

		public Utf8String ProductId
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_ProductId, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_ProductId);
			}
		}

		public Utf8String SandboxId
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_SandboxId, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_SandboxId);
			}
		}

		public Utf8String DeploymentId
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_DeploymentId, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_DeploymentId);
			}
		}

		public void Set(ref VerifyIdTokenCallbackInfo other)
		{
			this.ResultCode = other.ResultCode;
			this.ClientData = other.ClientData;
			this.ProductUserId = other.ProductUserId;
			this.IsAccountInfoPresent = other.IsAccountInfoPresent;
			this.AccountIdType = other.AccountIdType;
			this.AccountId = other.AccountId;
			this.Platform = other.Platform;
			this.DeviceType = other.DeviceType;
			this.ClientId = other.ClientId;
			this.ProductId = other.ProductId;
			this.SandboxId = other.SandboxId;
			this.DeploymentId = other.DeploymentId;
		}

		public void Set(ref VerifyIdTokenCallbackInfo? other)
		{
			if (other != null)
			{
				this.ResultCode = other.Value.ResultCode;
				this.ClientData = other.Value.ClientData;
				this.ProductUserId = other.Value.ProductUserId;
				this.IsAccountInfoPresent = other.Value.IsAccountInfoPresent;
				this.AccountIdType = other.Value.AccountIdType;
				this.AccountId = other.Value.AccountId;
				this.Platform = other.Value.Platform;
				this.DeviceType = other.Value.DeviceType;
				this.ClientId = other.Value.ClientId;
				this.ProductId = other.Value.ProductId;
				this.SandboxId = other.Value.SandboxId;
				this.DeploymentId = other.Value.DeploymentId;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_ClientData);
			Helper.Dispose(ref this.m_ProductUserId);
			Helper.Dispose(ref this.m_AccountId);
			Helper.Dispose(ref this.m_Platform);
			Helper.Dispose(ref this.m_DeviceType);
			Helper.Dispose(ref this.m_ClientId);
			Helper.Dispose(ref this.m_ProductId);
			Helper.Dispose(ref this.m_SandboxId);
			Helper.Dispose(ref this.m_DeploymentId);
		}

		public void Get(out VerifyIdTokenCallbackInfo output)
		{
			output = default(VerifyIdTokenCallbackInfo);
			output.Set(ref this);
		}
	}
}
