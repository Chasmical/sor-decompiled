using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.AntiCheatCommon
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct RegisterEventOptionsInternal : ISettable<RegisterEventOptions>, IDisposable
	{
		private int m_ApiVersion;

		private uint m_EventId;

		private IntPtr m_EventName;

		private AntiCheatCommonEventType m_EventType;

		private uint m_ParamDefsCount;

		private IntPtr m_ParamDefs;

		public uint EventId
		{
			set
			{
				this.m_EventId = value;
			}
		}

		public Utf8String EventName
		{
			set
			{
				Helper.Set(value, ref this.m_EventName);
			}
		}

		public AntiCheatCommonEventType EventType
		{
			set
			{
				this.m_EventType = value;
			}
		}

		public RegisterEventParamDef[] ParamDefs
		{
			set
			{
				Helper.Set<RegisterEventParamDef, RegisterEventParamDefInternal>(ref value, ref this.m_ParamDefs, out this.m_ParamDefsCount);
			}
		}

		public void Set(ref RegisterEventOptions other)
		{
			this.m_ApiVersion = 1;
			this.EventId = other.EventId;
			this.EventName = other.EventName;
			this.EventType = other.EventType;
			this.ParamDefs = other.ParamDefs;
		}

		public void Set(ref RegisterEventOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.EventId = other.Value.EventId;
				this.EventName = other.Value.EventName;
				this.EventType = other.Value.EventType;
				this.ParamDefs = other.Value.ParamDefs;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_EventName);
			Helper.Dispose(ref this.m_ParamDefs);
		}
	}
}
