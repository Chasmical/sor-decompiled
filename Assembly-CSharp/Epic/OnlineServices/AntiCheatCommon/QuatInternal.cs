using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.AntiCheatCommon
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct QuatInternal : IGettable<Quat>, ISettable<Quat>, IDisposable
	{
		private float m_w;

		private float m_x;

		private float m_y;

		private float m_z;

		public float w
		{
			get
			{
				return this.m_w;
			}
			set
			{
				this.m_w = value;
			}
		}

		public float x
		{
			get
			{
				return this.m_x;
			}
			set
			{
				this.m_x = value;
			}
		}

		public float y
		{
			get
			{
				return this.m_y;
			}
			set
			{
				this.m_y = value;
			}
		}

		public float z
		{
			get
			{
				return this.m_z;
			}
			set
			{
				this.m_z = value;
			}
		}

		public void Set(ref Quat other)
		{
			this.w = other.w;
			this.x = other.x;
			this.y = other.y;
			this.z = other.z;
		}

		public void Set(ref Quat? other)
		{
			if (other != null)
			{
				this.w = other.Value.w;
				this.x = other.Value.x;
				this.y = other.Value.y;
				this.z = other.Value.z;
			}
		}

		public void Dispose()
		{
		}

		public void Get(out Quat output)
		{
			output = default(Quat);
			output.Set(ref this);
		}
	}
}
