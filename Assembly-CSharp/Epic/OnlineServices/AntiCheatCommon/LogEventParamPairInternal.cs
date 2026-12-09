using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.AntiCheatCommon
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct LogEventParamPairInternal : IGettable<LogEventParamPair>, ISettable<LogEventParamPair>, IDisposable
	{
		private LogEventParamPairParamValueInternal m_ParamValue;

		public LogEventParamPairParamValue ParamValue
		{
			get
			{
				LogEventParamPairParamValue logEventParamPairParamValue;
				Helper.Get<LogEventParamPairParamValueInternal, LogEventParamPairParamValue>(ref this.m_ParamValue, out logEventParamPairParamValue);
				return logEventParamPairParamValue;
			}
			set
			{
				Helper.Set<LogEventParamPairParamValue, LogEventParamPairParamValueInternal>(ref value, ref this.m_ParamValue);
			}
		}

		public void Set(ref LogEventParamPair other)
		{
			this.ParamValue = other.ParamValue;
		}

		public void Set(ref LogEventParamPair? other)
		{
			if (other != null)
			{
				this.ParamValue = other.Value.ParamValue;
			}
		}

		public void Dispose()
		{
			Helper.Dispose<LogEventParamPairParamValueInternal>(ref this.m_ParamValue);
		}

		public void Get(out LogEventParamPair output)
		{
			output = default(LogEventParamPair);
			output.Set(ref this);
		}
	}
}
