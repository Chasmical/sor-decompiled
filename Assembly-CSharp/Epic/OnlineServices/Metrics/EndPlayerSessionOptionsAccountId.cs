using System;

namespace Epic.OnlineServices.Metrics
{
	public struct EndPlayerSessionOptionsAccountId
	{
		private MetricsAccountIdType m_AccountIdType;

		private EpicAccountId m_Epic;

		private Utf8String m_External;

		public MetricsAccountIdType AccountIdType
		{
			get
			{
				return this.m_AccountIdType;
			}
			private set
			{
				this.m_AccountIdType = value;
			}
		}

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
				Helper.Set<EpicAccountId, MetricsAccountIdType>(value, ref this.m_Epic, MetricsAccountIdType.Epic, ref this.m_AccountIdType, null);
			}
		}

		public Utf8String External
		{
			get
			{
				Utf8String utf8String;
				Helper.Get<Utf8String, MetricsAccountIdType>(this.m_External, out utf8String, this.m_AccountIdType, MetricsAccountIdType.External);
				return utf8String;
			}
			set
			{
				Helper.Set<Utf8String, MetricsAccountIdType>(value, ref this.m_External, MetricsAccountIdType.External, ref this.m_AccountIdType, null);
			}
		}

		public static implicit operator EndPlayerSessionOptionsAccountId(EpicAccountId value)
		{
			return new EndPlayerSessionOptionsAccountId
			{
				Epic = value
			};
		}

		public static implicit operator EndPlayerSessionOptionsAccountId(Utf8String value)
		{
			return new EndPlayerSessionOptionsAccountId
			{
				External = value
			};
		}

		public static implicit operator EndPlayerSessionOptionsAccountId(string value)
		{
			return new EndPlayerSessionOptionsAccountId
			{
				External = value
			};
		}

		internal void Set(ref EndPlayerSessionOptionsAccountIdInternal other)
		{
			this.Epic = other.Epic;
			this.External = other.External;
		}
	}
}
