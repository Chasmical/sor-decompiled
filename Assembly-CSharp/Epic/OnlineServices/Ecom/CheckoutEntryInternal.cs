using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Ecom
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct CheckoutEntryInternal : IGettable<CheckoutEntry>, ISettable<CheckoutEntry>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_OfferId;

		public Utf8String OfferId
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_OfferId, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_OfferId);
			}
		}

		public void Set(ref CheckoutEntry other)
		{
			this.m_ApiVersion = 1;
			this.OfferId = other.OfferId;
		}

		public void Set(ref CheckoutEntry? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.OfferId = other.Value.OfferId;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_OfferId);
		}

		public void Get(out CheckoutEntry output)
		{
			output = default(CheckoutEntry);
			output.Set(ref this);
		}
	}
}
