using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Connect
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct IdTokenInternal : IGettable<IdToken>, ISettable<IdToken>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_ProductUserId;

		private IntPtr m_JsonWebToken;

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

		public Utf8String JsonWebToken
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_JsonWebToken, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_JsonWebToken);
			}
		}

		public void Set(ref IdToken other)
		{
			this.m_ApiVersion = 1;
			this.ProductUserId = other.ProductUserId;
			this.JsonWebToken = other.JsonWebToken;
		}

		public void Set(ref IdToken? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.ProductUserId = other.Value.ProductUserId;
				this.JsonWebToken = other.Value.JsonWebToken;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_ProductUserId);
			Helper.Dispose(ref this.m_JsonWebToken);
		}

		public void Get(out IdToken output)
		{
			output = default(IdToken);
			output.Set(ref this);
		}
	}
}
