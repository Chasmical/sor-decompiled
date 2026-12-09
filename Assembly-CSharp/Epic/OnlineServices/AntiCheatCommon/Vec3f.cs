using System;

namespace Epic.OnlineServices.AntiCheatCommon
{
	public struct Vec3f
	{
		public float x { readonly get; set; }

		public float y { readonly get; set; }

		public float z { readonly get; set; }

		internal void Set(ref Vec3fInternal other)
		{
			this.x = other.x;
			this.y = other.y;
			this.z = other.z;
		}
	}
}
