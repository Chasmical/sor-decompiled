using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.ProgressionSnapshot
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct AddProgressionOptionsInternal : ISettable<AddProgressionOptions>, IDisposable
	{
		private int m_ApiVersion;

		private uint m_SnapshotId;

		private IntPtr m_Key;

		private IntPtr m_Value;

		public uint SnapshotId
		{
			set
			{
				this.m_SnapshotId = value;
			}
		}

		public Utf8String Key
		{
			set
			{
				Helper.Set(value, ref this.m_Key);
			}
		}

		public Utf8String Value
		{
			set
			{
				Helper.Set(value, ref this.m_Value);
			}
		}

		public void Set(ref AddProgressionOptions other)
		{
			this.m_ApiVersion = 1;
			this.SnapshotId = other.SnapshotId;
			this.Key = other.Key;
			this.Value = other.Value;
		}

		public void Set(ref AddProgressionOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.SnapshotId = other.Value.SnapshotId;
				this.Key = other.Value.Key;
				this.Value = other.Value.Value;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_Key);
			Helper.Dispose(ref this.m_Value);
		}
	}
}
