using System;

namespace Epic.OnlineServices.AntiCheatCommon
{
	public struct Quat
	{
		public float w { readonly get; set; }

		public float x { readonly get; set; }

		public float y { readonly get; set; }

		public float z { readonly get; set; }

		internal void Set(ref QuatInternal other)
		{
			this.w = other.w;
			this.x = other.x;
			this.y = other.y;
			this.z = other.z;
		}
	}
}
