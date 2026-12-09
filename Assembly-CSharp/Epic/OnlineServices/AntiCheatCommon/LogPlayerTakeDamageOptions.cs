using System;

namespace Epic.OnlineServices.AntiCheatCommon
{
	public struct LogPlayerTakeDamageOptions
	{
		public IntPtr VictimPlayerHandle { readonly get; set; }

		public Vec3f? VictimPlayerPosition { readonly get; set; }

		public Quat? VictimPlayerViewRotation { readonly get; set; }

		public IntPtr AttackerPlayerHandle { readonly get; set; }

		public Vec3f? AttackerPlayerPosition { readonly get; set; }

		public Quat? AttackerPlayerViewRotation { readonly get; set; }

		public bool IsHitscanAttack { readonly get; set; }

		public bool HasLineOfSight { readonly get; set; }

		public bool IsCriticalHit { readonly get; set; }

		internal uint HitBoneId_DEPRECATED { readonly get; set; }

		public float DamageTaken { readonly get; set; }

		public float HealthRemaining { readonly get; set; }

		public AntiCheatCommonPlayerTakeDamageSource DamageSource { readonly get; set; }

		public AntiCheatCommonPlayerTakeDamageType DamageType { readonly get; set; }

		public AntiCheatCommonPlayerTakeDamageResult DamageResult { readonly get; set; }

		public LogPlayerUseWeaponData? PlayerUseWeaponData { readonly get; set; }

		public uint TimeSincePlayerUseWeaponMs { readonly get; set; }

		public Vec3f? DamagePosition { readonly get; set; }

		public Vec3f? AttackerPlayerViewPosition { readonly get; set; }
	}
}
