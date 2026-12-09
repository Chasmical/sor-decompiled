using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Sanctions
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct CopyPlayerSanctionByIndexOptionsInternal : ISettable<CopyPlayerSanctionByIndexOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_TargetUserId;

		private uint m_SanctionIndex;

		public ProductUserId TargetUserId
		{
			set
			{
				Helper.Set(value, ref this.m_TargetUserId);
			}
		}

		public uint SanctionIndex
		{
			set
			{
				this.m_SanctionIndex = value;
			}
		}

		public void Set(ref CopyPlayerSanctionByIndexOptions other)
		{
			this.m_ApiVersion = 1;
			this.TargetUserId = other.TargetUserId;
			this.SanctionIndex = other.SanctionIndex;
		}

		public void Set(ref CopyPlayerSanctionByIndexOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.TargetUserId = other.Value.TargetUserId;
				this.SanctionIndex = other.Value.SanctionIndex;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_TargetUserId);
		}
	}
}
