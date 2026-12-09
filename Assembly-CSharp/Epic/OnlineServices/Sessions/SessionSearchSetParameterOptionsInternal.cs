using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Sessions
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct SessionSearchSetParameterOptionsInternal : ISettable<SessionSearchSetParameterOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_Parameter;

		private ComparisonOp m_ComparisonOp;

		public AttributeData? Parameter
		{
			set
			{
				Helper.Set<AttributeData, AttributeDataInternal>(ref value, ref this.m_Parameter);
			}
		}

		public ComparisonOp ComparisonOp
		{
			set
			{
				this.m_ComparisonOp = value;
			}
		}

		public void Set(ref SessionSearchSetParameterOptions other)
		{
			this.m_ApiVersion = 1;
			this.Parameter = other.Parameter;
			this.ComparisonOp = other.ComparisonOp;
		}

		public void Set(ref SessionSearchSetParameterOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.Parameter = other.Value.Parameter;
				this.ComparisonOp = other.Value.ComparisonOp;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_Parameter);
		}
	}
}
