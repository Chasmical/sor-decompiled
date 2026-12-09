using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Connect
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct CopyProductUserExternalAccountByIndexOptionsInternal : ISettable<CopyProductUserExternalAccountByIndexOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_TargetUserId;

		private uint m_ExternalAccountInfoIndex;

		public ProductUserId TargetUserId
		{
			set
			{
				Helper.Set(value, ref this.m_TargetUserId);
			}
		}

		public uint ExternalAccountInfoIndex
		{
			set
			{
				this.m_ExternalAccountInfoIndex = value;
			}
		}

		public void Set(ref CopyProductUserExternalAccountByIndexOptions other)
		{
			this.m_ApiVersion = 1;
			this.TargetUserId = other.TargetUserId;
			this.ExternalAccountInfoIndex = other.ExternalAccountInfoIndex;
		}

		public void Set(ref CopyProductUserExternalAccountByIndexOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.TargetUserId = other.Value.TargetUserId;
				this.ExternalAccountInfoIndex = other.Value.ExternalAccountInfoIndex;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_TargetUserId);
		}
	}
}
