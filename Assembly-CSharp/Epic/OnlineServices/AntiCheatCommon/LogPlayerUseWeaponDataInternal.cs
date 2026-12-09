using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.AntiCheatCommon
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct LogPlayerUseWeaponDataInternal : IGettable<LogPlayerUseWeaponData>, ISettable<LogPlayerUseWeaponData>, IDisposable
	{
		private IntPtr m_PlayerHandle;

		private IntPtr m_PlayerPosition;

		private IntPtr m_PlayerViewRotation;

		private int m_IsPlayerViewZoomed;

		private int m_IsMeleeAttack;

		private IntPtr m_WeaponName;

		public IntPtr PlayerHandle
		{
			get
			{
				return this.m_PlayerHandle;
			}
			set
			{
				this.m_PlayerHandle = value;
			}
		}

		public Vec3f? PlayerPosition
		{
			get
			{
				Vec3f? vec3f;
				Helper.Get<Vec3fInternal, Vec3f>(this.m_PlayerPosition, out vec3f);
				return vec3f;
			}
			set
			{
				Helper.Set<Vec3f, Vec3fInternal>(ref value, ref this.m_PlayerPosition);
			}
		}

		public Quat? PlayerViewRotation
		{
			get
			{
				Quat? quat;
				Helper.Get<QuatInternal, Quat>(this.m_PlayerViewRotation, out quat);
				return quat;
			}
			set
			{
				Helper.Set<Quat, QuatInternal>(ref value, ref this.m_PlayerViewRotation);
			}
		}

		public bool IsPlayerViewZoomed
		{
			get
			{
				bool flag;
				Helper.Get(this.m_IsPlayerViewZoomed, out flag);
				return flag;
			}
			set
			{
				Helper.Set(value, ref this.m_IsPlayerViewZoomed);
			}
		}

		public bool IsMeleeAttack
		{
			get
			{
				bool flag;
				Helper.Get(this.m_IsMeleeAttack, out flag);
				return flag;
			}
			set
			{
				Helper.Set(value, ref this.m_IsMeleeAttack);
			}
		}

		public Utf8String WeaponName
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_WeaponName, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_WeaponName);
			}
		}

		public void Set(ref LogPlayerUseWeaponData other)
		{
			this.PlayerHandle = other.PlayerHandle;
			this.PlayerPosition = other.PlayerPosition;
			this.PlayerViewRotation = other.PlayerViewRotation;
			this.IsPlayerViewZoomed = other.IsPlayerViewZoomed;
			this.IsMeleeAttack = other.IsMeleeAttack;
			this.WeaponName = other.WeaponName;
		}

		public void Set(ref LogPlayerUseWeaponData? other)
		{
			if (other != null)
			{
				this.PlayerHandle = other.Value.PlayerHandle;
				this.PlayerPosition = other.Value.PlayerPosition;
				this.PlayerViewRotation = other.Value.PlayerViewRotation;
				this.IsPlayerViewZoomed = other.Value.IsPlayerViewZoomed;
				this.IsMeleeAttack = other.Value.IsMeleeAttack;
				this.WeaponName = other.Value.WeaponName;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_PlayerHandle);
			Helper.Dispose(ref this.m_PlayerPosition);
			Helper.Dispose(ref this.m_PlayerViewRotation);
			Helper.Dispose(ref this.m_WeaponName);
		}

		public void Get(out LogPlayerUseWeaponData output)
		{
			output = default(LogPlayerUseWeaponData);
			output.Set(ref this);
		}
	}
}
