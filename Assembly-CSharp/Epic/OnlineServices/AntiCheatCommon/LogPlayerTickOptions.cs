using System;

namespace Epic.OnlineServices.AntiCheatCommon
{
	public struct LogPlayerTickOptions
	{
		public IntPtr PlayerHandle { readonly get; set; }

		public Vec3f? PlayerPosition { readonly get; set; }

		public Quat? PlayerViewRotation { readonly get; set; }

		public bool IsPlayerViewZoomed { readonly get; set; }

		public float PlayerHealth { readonly get; set; }

		public AntiCheatCommonPlayerMovementState PlayerMovementState { readonly get; set; }

		public Vec3f? PlayerViewPosition { readonly get; set; }
	}
}
