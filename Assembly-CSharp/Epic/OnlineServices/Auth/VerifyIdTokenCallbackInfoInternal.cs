using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Auth
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct VerifyIdTokenCallbackInfoInternal : ICallbackInfoInternal, IGettable<VerifyIdTokenCallbackInfo>, ISettable<VerifyIdTokenCallbackInfo>, IDisposable
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_ApplicationId;

		private IntPtr m_ClientId;

		private IntPtr m_ProductId;

		private IntPtr m_SandboxId;

		private IntPtr m_DeploymentId;

		private IntPtr m_DisplayName;

		private int m_IsExternalAccountInfoPresent;

		private ExternalAccountType m_ExternalAccountIdType;

		private IntPtr m_ExternalAccountId;

		private IntPtr m_ExternalAccountDisplayName;

		private IntPtr m_Platform;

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

		public Utf8String ApplicationId
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_ApplicationId, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_ApplicationId);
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

		public Utf8String DisplayName
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_DisplayName, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_DisplayName);
			}
		}

		public bool IsExternalAccountInfoPresent
		{
			get
			{
				bool flag;
				Helper.Get(this.m_IsExternalAccountInfoPresent, out flag);
				return flag;
			}
			set
			{
				Helper.Set(value, ref this.m_IsExternalAccountInfoPresent);
			}
		}

		public ExternalAccountType ExternalAccountIdType
		{
			get
			{
				return this.m_ExternalAccountIdType;
			}
			set
			{
				this.m_ExternalAccountIdType = value;
			}
		}

		public Utf8String ExternalAccountId
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_ExternalAccountId, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_ExternalAccountId);
			}
		}

		public Utf8String ExternalAccountDisplayName
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_ExternalAccountDisplayName, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_ExternalAccountDisplayName);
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

		public void Set(ref VerifyIdTokenCallbackInfo other)
		{
			this.ResultCode = other.ResultCode;
			this.ClientData = other.ClientData;
			this.ApplicationId = other.ApplicationId;
			this.ClientId = other.ClientId;
			this.ProductId = other.ProductId;
			this.SandboxId = other.SandboxId;
			this.DeploymentId = other.DeploymentId;
			this.DisplayName = other.DisplayName;
			this.IsExternalAccountInfoPresent = other.IsExternalAccountInfoPresent;
			this.ExternalAccountIdType = other.ExternalAccountIdType;
			this.ExternalAccountId = other.ExternalAccountId;
			this.ExternalAccountDisplayName = other.ExternalAccountDisplayName;
			this.Platform = other.Platform;
		}

		public void Set(ref VerifyIdTokenCallbackInfo? other)
		{
			if (other != null)
			{
				this.ResultCode = other.Value.ResultCode;
				this.ClientData = other.Value.ClientData;
				this.ApplicationId = other.Value.ApplicationId;
				this.ClientId = other.Value.ClientId;
				this.ProductId = other.Value.ProductId;
				this.SandboxId = other.Value.SandboxId;
				this.DeploymentId = other.Value.DeploymentId;
				this.DisplayName = other.Value.DisplayName;
				this.IsExternalAccountInfoPresent = other.Value.IsExternalAccountInfoPresent;
				this.ExternalAccountIdType = other.Value.ExternalAccountIdType;
				this.ExternalAccountId = other.Value.ExternalAccountId;
				this.ExternalAccountDisplayName = other.Value.ExternalAccountDisplayName;
				this.Platform = other.Value.Platform;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_ClientData);
			Helper.Dispose(ref this.m_ApplicationId);
			Helper.Dispose(ref this.m_ClientId);
			Helper.Dispose(ref this.m_ProductId);
			Helper.Dispose(ref this.m_SandboxId);
			Helper.Dispose(ref this.m_DeploymentId);
			Helper.Dispose(ref this.m_DisplayName);
			Helper.Dispose(ref this.m_ExternalAccountId);
			Helper.Dispose(ref this.m_ExternalAccountDisplayName);
			Helper.Dispose(ref this.m_Platform);
		}

		public void Get(out VerifyIdTokenCallbackInfo output)
		{
			output = default(VerifyIdTokenCallbackInfo);
			output.Set(ref this);
		}
	}
}
