using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Metrics
{
	[StructLayout(LayoutKind.Explicit, Pack = 4)]
	internal struct BeginPlayerSessionOptionsAccountIdInternal : IGettable<BeginPlayerSessionOptionsAccountId>, ISettable<BeginPlayerSessionOptionsAccountId>, IDisposable
	{
		[FieldOffset(0)]
		private MetricsAccountIdType m_AccountIdType;

		[FieldOffset(4)]
		private IntPtr m_Epic;

		[FieldOffset(4)]
		private IntPtr m_External;

		public EpicAccountId Epic
		{
			get
			{
				EpicAccountId epicAccountId;
				Helper.Get<EpicAccountId, MetricsAccountIdType>(this.m_Epic, out epicAccountId, this.m_AccountIdType, MetricsAccountIdType.Epic);
				return epicAccountId;
			}
			set
			{
				Helper.Set<MetricsAccountIdType>(value, ref this.m_Epic, MetricsAccountIdType.Epic, ref this.m_AccountIdType, this);
			}
		}

		public Utf8String External
		{
			get
			{
				Utf8String utf8String;
				Helper.Get<MetricsAccountIdType>(this.m_External, out utf8String, this.m_AccountIdType, MetricsAccountIdType.External);
				return utf8String;
			}
			set
			{
				Helper.Set<MetricsAccountIdType>(value, ref this.m_External, MetricsAccountIdType.External, ref this.m_AccountIdType, this);
			}
		}

		public void Set(ref BeginPlayerSessionOptionsAccountId other)
		{
			this.Epic = other.Epic;
			this.External = other.External;
		}

		public void Set(ref BeginPlayerSessionOptionsAccountId? other)
		{
			if (other != null)
			{
				this.Epic = other.Value.Epic;
				this.External = other.Value.External;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_Epic);
			Helper.Dispose<MetricsAccountIdType>(ref this.m_External, this.m_AccountIdType, MetricsAccountIdType.External);
		}

		public void Get(out BeginPlayerSessionOptionsAccountId output)
		{
			output = default(BeginPlayerSessionOptionsAccountId);
			output.Set(ref this);
		}
	}
}
