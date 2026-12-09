using System;

namespace Epic.OnlineServices.AntiCheatCommon
{
	public struct LogPlayerUseWeaponData
	{
		public IntPtr PlayerHandle { readonly get; set; }

		public Vec3f? PlayerPosition { readonly get; set; }

		public Quat? PlayerViewRotation { readonly get; set; }

		public bool IsPlayerViewZoomed { readonly get; set; }

		public bool IsMeleeAttack { readonly get; set; }

		public Utf8String WeaponName { readonly get; set; }

		internal void Set(ref LogPlayerUseWeaponDataInternal other)
		{
			this.PlayerHandle = other.PlayerHandle;
			this.PlayerPosition = other.PlayerPosition;
			this.PlayerViewRotation = other.PlayerViewRotation;
			this.IsPlayerViewZoomed = other.IsPlayerViewZoomed;
			this.IsMeleeAttack = other.IsMeleeAttack;
			this.WeaponName = other.WeaponName;
		}
	}
}
