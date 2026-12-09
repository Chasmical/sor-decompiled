using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Achievements
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct StatThresholdsInternal : IGettable<StatThresholds>, ISettable<StatThresholds>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_Name;

		private int m_Threshold;

		public Utf8String Name
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_Name, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_Name);
			}
		}

		public int Threshold
		{
			get
			{
				return this.m_Threshold;
			}
			set
			{
				this.m_Threshold = value;
			}
		}

		public void Set(ref StatThresholds other)
		{
			this.m_ApiVersion = 1;
			this.Name = other.Name;
			this.Threshold = other.Threshold;
		}

		public void Set(ref StatThresholds? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.Name = other.Value.Name;
				this.Threshold = other.Value.Threshold;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_Name);
		}

		public void Get(out StatThresholds output)
		{
			output = default(StatThresholds);
			output.Set(ref this);
		}
	}
}
