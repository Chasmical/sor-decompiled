using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Ecom
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct CopyOfferByIndexOptionsInternal : ISettable<CopyOfferByIndexOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private uint m_OfferIndex;

		public EpicAccountId LocalUserId
		{
			set
			{
				Helper.Set(value, ref this.m_LocalUserId);
			}
		}

		public uint OfferIndex
		{
			set
			{
				this.m_OfferIndex = value;
			}
		}

		public void Set(ref CopyOfferByIndexOptions other)
		{
			this.m_ApiVersion = 3;
			this.LocalUserId = other.LocalUserId;
			this.OfferIndex = other.OfferIndex;
		}

		public void Set(ref CopyOfferByIndexOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 3;
				this.LocalUserId = other.Value.LocalUserId;
				this.OfferIndex = other.Value.OfferIndex;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_LocalUserId);
		}
	}
}
