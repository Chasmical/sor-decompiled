using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Sessions
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct SessionSearchRemoveParameterOptionsInternal : ISettable<SessionSearchRemoveParameterOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_Key;

		private ComparisonOp m_ComparisonOp;

		public Utf8String Key
		{
			set
			{
				Helper.Set(value, ref this.m_Key);
			}
		}

		public ComparisonOp ComparisonOp
		{
			set
			{
				this.m_ComparisonOp = value;
			}
		}

		public void Set(ref SessionSearchRemoveParameterOptions other)
		{
			this.m_ApiVersion = 1;
			this.Key = other.Key;
			this.ComparisonOp = other.ComparisonOp;
		}

		public void Set(ref SessionSearchRemoveParameterOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.Key = other.Value.Key;
				this.ComparisonOp = other.Value.ComparisonOp;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_Key);
		}
	}
}
