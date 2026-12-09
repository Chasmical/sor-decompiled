using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Connect
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct TransferDeviceIdAccountOptionsInternal : ISettable<TransferDeviceIdAccountOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_PrimaryLocalUserId;

		private IntPtr m_LocalDeviceUserId;

		private IntPtr m_ProductUserIdToPreserve;

		public ProductUserId PrimaryLocalUserId
		{
			set
			{
				Helper.Set(value, ref this.m_PrimaryLocalUserId);
			}
		}

		public ProductUserId LocalDeviceUserId
		{
			set
			{
				Helper.Set(value, ref this.m_LocalDeviceUserId);
			}
		}

		public ProductUserId ProductUserIdToPreserve
		{
			set
			{
				Helper.Set(value, ref this.m_ProductUserIdToPreserve);
			}
		}

		public void Set(ref TransferDeviceIdAccountOptions other)
		{
			this.m_ApiVersion = 1;
			this.PrimaryLocalUserId = other.PrimaryLocalUserId;
			this.LocalDeviceUserId = other.LocalDeviceUserId;
			this.ProductUserIdToPreserve = other.ProductUserIdToPreserve;
		}

		public void Set(ref TransferDeviceIdAccountOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.PrimaryLocalUserId = other.Value.PrimaryLocalUserId;
				this.LocalDeviceUserId = other.Value.LocalDeviceUserId;
				this.ProductUserIdToPreserve = other.Value.ProductUserIdToPreserve;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_PrimaryLocalUserId);
			Helper.Dispose(ref this.m_LocalDeviceUserId);
			Helper.Dispose(ref this.m_ProductUserIdToPreserve);
		}
	}
}
