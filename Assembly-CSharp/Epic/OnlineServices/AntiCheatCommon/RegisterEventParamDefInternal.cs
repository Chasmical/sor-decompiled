using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.AntiCheatCommon
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct RegisterEventParamDefInternal : IGettable<RegisterEventParamDef>, ISettable<RegisterEventParamDef>, IDisposable
	{
		private IntPtr m_ParamName;

		private AntiCheatCommonEventParamType m_ParamType;

		public Utf8String ParamName
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_ParamName, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_ParamName);
			}
		}

		public AntiCheatCommonEventParamType ParamType
		{
			get
			{
				return this.m_ParamType;
			}
			set
			{
				this.m_ParamType = value;
			}
		}

		public void Set(ref RegisterEventParamDef other)
		{
			this.ParamName = other.ParamName;
			this.ParamType = other.ParamType;
		}

		public void Set(ref RegisterEventParamDef? other)
		{
			if (other != null)
			{
				this.ParamName = other.Value.ParamName;
				this.ParamType = other.Value.ParamType;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_ParamName);
		}

		public void Get(out RegisterEventParamDef output)
		{
			output = default(RegisterEventParamDef);
			output.Set(ref this);
		}
	}
}
