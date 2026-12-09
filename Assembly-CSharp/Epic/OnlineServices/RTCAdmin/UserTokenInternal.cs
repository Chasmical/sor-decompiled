using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.RTCAdmin
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct UserTokenInternal : IGettable<UserToken>, ISettable<UserToken>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_ProductUserId;

		private IntPtr m_Token;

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

		public Utf8String Token
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_Token, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_Token);
			}
		}

		public void Set(ref UserToken other)
		{
			this.m_ApiVersion = 1;
			this.ProductUserId = other.ProductUserId;
			this.Token = other.Token;
		}

		public void Set(ref UserToken? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.ProductUserId = other.Value.ProductUserId;
				this.Token = other.Value.Token;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_ProductUserId);
			Helper.Dispose(ref this.m_Token);
		}

		public void Get(out UserToken output)
		{
			output = default(UserToken);
			output.Set(ref this);
		}
	}
}
