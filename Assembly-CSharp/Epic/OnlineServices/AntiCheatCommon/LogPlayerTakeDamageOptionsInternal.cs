using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.AntiCheatCommon
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct LogPlayerTakeDamageOptionsInternal : ISettable<LogPlayerTakeDamageOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_VictimPlayerHandle;

		private IntPtr m_VictimPlayerPosition;

		private IntPtr m_VictimPlayerViewRotation;

		private IntPtr m_AttackerPlayerHandle;

		private IntPtr m_AttackerPlayerPosition;

		private IntPtr m_AttackerPlayerViewRotation;

		private int m_IsHitscanAttack;

		private int m_HasLineOfSight;

		private int m_IsCriticalHit;

		private uint m_HitBoneId_DEPRECATED;

		private float m_DamageTaken;

		private float m_HealthRemaining;

		private AntiCheatCommonPlayerTakeDamageSource m_DamageSource;

		private AntiCheatCommonPlayerTakeDamageType m_DamageType;

		private AntiCheatCommonPlayerTakeDamageResult m_DamageResult;

		private IntPtr m_PlayerUseWeaponData;

		private uint m_TimeSincePlayerUseWeaponMs;

		private IntPtr m_DamagePosition;

		private IntPtr m_AttackerPlayerViewPosition;

		public IntPtr VictimPlayerHandle
		{
			set
			{
				this.m_VictimPlayerHandle = value;
			}
		}

		public Vec3f? VictimPlayerPosition
		{
			set
			{
				Helper.Set<Vec3f, Vec3fInternal>(ref value, ref this.m_VictimPlayerPosition);
			}
		}

		public Quat? VictimPlayerViewRotation
		{
			set
			{
				Helper.Set<Quat, QuatInternal>(ref value, ref this.m_VictimPlayerViewRotation);
			}
		}

		public IntPtr AttackerPlayerHandle
		{
			set
			{
				this.m_AttackerPlayerHandle = value;
			}
		}

		public Vec3f? AttackerPlayerPosition
		{
			set
			{
				Helper.Set<Vec3f, Vec3fInternal>(ref value, ref this.m_AttackerPlayerPosition);
			}
		}

		public Quat? AttackerPlayerViewRotation
		{
			set
			{
				Helper.Set<Quat, QuatInternal>(ref value, ref this.m_AttackerPlayerViewRotation);
			}
		}

		public bool IsHitscanAttack
		{
			set
			{
				Helper.Set(value, ref this.m_IsHitscanAttack);
			}
		}

		public bool HasLineOfSight
		{
			set
			{
				Helper.Set(value, ref this.m_HasLineOfSight);
			}
		}

		public bool IsCriticalHit
		{
			set
			{
				Helper.Set(value, ref this.m_IsCriticalHit);
			}
		}

		public uint HitBoneId_DEPRECATED
		{
			set
			{
				this.m_HitBoneId_DEPRECATED = value;
			}
		}

		public float DamageTaken
		{
			set
			{
				this.m_DamageTaken = value;
			}
		}

		public float HealthRemaining
		{
			set
			{
				this.m_HealthRemaining = value;
			}
		}

		public AntiCheatCommonPlayerTakeDamageSource DamageSource
		{
			set
			{
				this.m_DamageSource = value;
			}
		}

		public AntiCheatCommonPlayerTakeDamageType DamageType
		{
			set
			{
				this.m_DamageType = value;
			}
		}

		public AntiCheatCommonPlayerTakeDamageResult DamageResult
		{
			set
			{
				this.m_DamageResult = value;
			}
		}

		public LogPlayerUseWeaponData? PlayerUseWeaponData
		{
			set
			{
				Helper.Set<LogPlayerUseWeaponData, LogPlayerUseWeaponDataInternal>(ref value, ref this.m_PlayerUseWeaponData);
			}
		}

		public uint TimeSincePlayerUseWeaponMs
		{
			set
			{
				this.m_TimeSincePlayerUseWeaponMs = value;
			}
		}

		public Vec3f? DamagePosition
		{
			set
			{
				Helper.Set<Vec3f, Vec3fInternal>(ref value, ref this.m_DamagePosition);
			}
		}

		public Vec3f? AttackerPlayerViewPosition
		{
			set
			{
				Helper.Set<Vec3f, Vec3fInternal>(ref value, ref this.m_AttackerPlayerViewPosition);
			}
		}

		public void Set(ref LogPlayerTakeDamageOptions other)
		{
			this.m_ApiVersion = 4;
			this.VictimPlayerHandle = other.VictimPlayerHandle;
			this.VictimPlayerPosition = other.VictimPlayerPosition;
			this.VictimPlayerViewRotation = other.VictimPlayerViewRotation;
			this.AttackerPlayerHandle = other.AttackerPlayerHandle;
			this.AttackerPlayerPosition = other.AttackerPlayerPosition;
			this.AttackerPlayerViewRotation = other.AttackerPlayerViewRotation;
			this.IsHitscanAttack = other.IsHitscanAttack;
			this.HasLineOfSight = other.HasLineOfSight;
			this.IsCriticalHit = other.IsCriticalHit;
			this.HitBoneId_DEPRECATED = other.HitBoneId_DEPRECATED;
			this.DamageTaken = other.DamageTaken;
			this.HealthRemaining = other.HealthRemaining;
			this.DamageSource = other.DamageSource;
			this.DamageType = other.DamageType;
			this.DamageResult = other.DamageResult;
			this.PlayerUseWeaponData = other.PlayerUseWeaponData;
			this.TimeSincePlayerUseWeaponMs = other.TimeSincePlayerUseWeaponMs;
			this.DamagePosition = other.DamagePosition;
			this.AttackerPlayerViewPosition = other.AttackerPlayerViewPosition;
		}

		public void Set(ref LogPlayerTakeDamageOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 4;
				this.VictimPlayerHandle = other.Value.VictimPlayerHandle;
				this.VictimPlayerPosition = other.Value.VictimPlayerPosition;
				this.VictimPlayerViewRotation = other.Value.VictimPlayerViewRotation;
				this.AttackerPlayerHandle = other.Value.AttackerPlayerHandle;
				this.AttackerPlayerPosition = other.Value.AttackerPlayerPosition;
				this.AttackerPlayerViewRotation = other.Value.AttackerPlayerViewRotation;
				this.IsHitscanAttack = other.Value.IsHitscanAttack;
				this.HasLineOfSight = other.Value.HasLineOfSight;
				this.IsCriticalHit = other.Value.IsCriticalHit;
				this.HitBoneId_DEPRECATED = other.Value.HitBoneId_DEPRECATED;
				this.DamageTaken = other.Value.DamageTaken;
				this.HealthRemaining = other.Value.HealthRemaining;
				this.DamageSource = other.Value.DamageSource;
				this.DamageType = other.Value.DamageType;
				this.DamageResult = other.Value.DamageResult;
				this.PlayerUseWeaponData = other.Value.PlayerUseWeaponData;
				this.TimeSincePlayerUseWeaponMs = other.Value.TimeSincePlayerUseWeaponMs;
				this.DamagePosition = other.Value.DamagePosition;
				this.AttackerPlayerViewPosition = other.Value.AttackerPlayerViewPosition;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_VictimPlayerHandle);
			Helper.Dispose(ref this.m_VictimPlayerPosition);
			Helper.Dispose(ref this.m_VictimPlayerViewRotation);
			Helper.Dispose(ref this.m_AttackerPlayerHandle);
			Helper.Dispose(ref this.m_AttackerPlayerPosition);
			Helper.Dispose(ref this.m_AttackerPlayerViewRotation);
			Helper.Dispose(ref this.m_PlayerUseWeaponData);
			Helper.Dispose(ref this.m_DamagePosition);
			Helper.Dispose(ref this.m_AttackerPlayerViewPosition);
		}
	}
}
