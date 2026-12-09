using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Connect
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct ExternalAccountInfoInternal : IGettable<ExternalAccountInfo>, ISettable<ExternalAccountInfo>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_ProductUserId;

		private IntPtr m_DisplayName;

		private IntPtr m_AccountId;

		private ExternalAccountType m_AccountIdType;

		private long m_LastLoginTime;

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

		public DateTimeOffset? LastLoginTime
		{
			get
			{
				DateTimeOffset? dateTimeOffset;
				Helper.Get(this.m_LastLoginTime, out dateTimeOffset);
				return dateTimeOffset;
			}
			set
			{
				Helper.Set(value, ref this.m_LastLoginTime);
			}
		}

		public void Set(ref ExternalAccountInfo other)
		{
			this.m_ApiVersion = 1;
			this.ProductUserId = other.ProductUserId;
			this.DisplayName = other.DisplayName;
			this.AccountId = other.AccountId;
			this.AccountIdType = other.AccountIdType;
			this.LastLoginTime = other.LastLoginTime;
		}

		public void Set(ref ExternalAccountInfo? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.ProductUserId = other.Value.ProductUserId;
				this.DisplayName = other.Value.DisplayName;
				this.AccountId = other.Value.AccountId;
				this.AccountIdType = other.Value.AccountIdType;
				this.LastLoginTime = other.Value.LastLoginTime;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_ProductUserId);
			Helper.Dispose(ref this.m_DisplayName);
			Helper.Dispose(ref this.m_AccountId);
		}

		public void Get(out ExternalAccountInfo output)
		{
			output = default(ExternalAccountInfo);
			output.Set(ref this);
		}
	}
}
