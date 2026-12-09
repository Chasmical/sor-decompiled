using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.KWS
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct QueryPermissionsCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryPermissionsCallbackInfo>, ISettable<QueryPermissionsCallbackInfo>, IDisposable
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		private IntPtr m_KWSUserId;

		private IntPtr m_DateOfBirth;

		private int m_IsMinor;

		private IntPtr m_ParentEmail;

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

		public Utf8String KWSUserId
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_KWSUserId, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_KWSUserId);
			}
		}

		public Utf8String DateOfBirth
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_DateOfBirth, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_DateOfBirth);
			}
		}

		public bool IsMinor
		{
			get
			{
				bool flag;
				Helper.Get(this.m_IsMinor, out flag);
				return flag;
			}
			set
			{
				Helper.Set(value, ref this.m_IsMinor);
			}
		}

		public Utf8String ParentEmail
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_ParentEmail, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_ParentEmail);
			}
		}

		public void Set(ref QueryPermissionsCallbackInfo other)
		{
			this.ResultCode = other.ResultCode;
			this.ClientData = other.ClientData;
			this.LocalUserId = other.LocalUserId;
			this.KWSUserId = other.KWSUserId;
			this.DateOfBirth = other.DateOfBirth;
			this.IsMinor = other.IsMinor;
			this.ParentEmail = other.ParentEmail;
		}

		public void Set(ref QueryPermissionsCallbackInfo? other)
		{
			if (other != null)
			{
				this.ResultCode = other.Value.ResultCode;
				this.ClientData = other.Value.ClientData;
				this.LocalUserId = other.Value.LocalUserId;
				this.KWSUserId = other.Value.KWSUserId;
				this.DateOfBirth = other.Value.DateOfBirth;
				this.IsMinor = other.Value.IsMinor;
				this.ParentEmail = other.Value.ParentEmail;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_ClientData);
			Helper.Dispose(ref this.m_LocalUserId);
			Helper.Dispose(ref this.m_KWSUserId);
			Helper.Dispose(ref this.m_DateOfBirth);
			Helper.Dispose(ref this.m_ParentEmail);
		}

		public void Get(out QueryPermissionsCallbackInfo output)
		{
			output = default(QueryPermissionsCallbackInfo);
			output.Set(ref this);
		}
	}
}
