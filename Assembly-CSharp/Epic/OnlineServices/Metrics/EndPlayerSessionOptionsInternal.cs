using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Metrics
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct EndPlayerSessionOptionsInternal : ISettable<EndPlayerSessionOptions>, IDisposable
	{
		private int m_ApiVersion;

		private EndPlayerSessionOptionsAccountIdInternal m_AccountId;

		public EndPlayerSessionOptionsAccountId AccountId
		{
			set
			{
				Helper.Set<EndPlayerSessionOptionsAccountId, EndPlayerSessionOptionsAccountIdInternal>(ref value, ref this.m_AccountId);
			}
		}

		public void Set(ref EndPlayerSessionOptions other)
		{
			this.m_ApiVersion = 1;
			this.AccountId = other.AccountId;
		}

		public void Set(ref EndPlayerSessionOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.AccountId = other.Value.AccountId;
			}
		}

		public void Dispose()
		{
			Helper.Dispose<EndPlayerSessionOptionsAccountIdInternal>(ref this.m_AccountId);
		}
	}
}
