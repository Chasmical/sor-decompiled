using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.AntiCheatCommon
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct Vec3fInternal : IGettable<Vec3f>, ISettable<Vec3f>, IDisposable
	{
		private float m_x;

		private float m_y;

		private float m_z;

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

		public void Set(ref Vec3f other)
		{
			this.x = other.x;
			this.y = other.y;
			this.z = other.z;
		}

		public void Set(ref Vec3f? other)
		{
			if (other != null)
			{
				this.x = other.Value.x;
				this.y = other.Value.y;
				this.z = other.Value.z;
			}
		}

		public void Dispose()
		{
		}

		public void Get(out Vec3f output)
		{
			output = default(Vec3f);
			output.Set(ref this);
		}
	}
}
