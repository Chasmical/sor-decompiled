using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.AntiCheatCommon
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct LogPlayerTickOptionsInternal : ISettable<LogPlayerTickOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_PlayerHandle;

		private IntPtr m_PlayerPosition;

		private IntPtr m_PlayerViewRotation;

		private int m_IsPlayerViewZoomed;

		private float m_PlayerHealth;

		private AntiCheatCommonPlayerMovementState m_PlayerMovementState;

		private IntPtr m_PlayerViewPosition;

		public IntPtr PlayerHandle
		{
			set
			{
				this.m_PlayerHandle = value;
			}
		}

		public Vec3f? PlayerPosition
		{
			set
			{
				Helper.Set<Vec3f, Vec3fInternal>(ref value, ref this.m_PlayerPosition);
			}
		}

		public Quat? PlayerViewRotation
		{
			set
			{
				Helper.Set<Quat, QuatInternal>(ref value, ref this.m_PlayerViewRotation);
			}
		}

		public bool IsPlayerViewZoomed
		{
			set
			{
				Helper.Set(value, ref this.m_IsPlayerViewZoomed);
			}
		}

		public float PlayerHealth
		{
			set
			{
				this.m_PlayerHealth = value;
			}
		}

		public AntiCheatCommonPlayerMovementState PlayerMovementState
		{
			set
			{
				this.m_PlayerMovementState = value;
			}
		}

		public Vec3f? PlayerViewPosition
		{
			set
			{
				Helper.Set<Vec3f, Vec3fInternal>(ref value, ref this.m_PlayerViewPosition);
			}
		}

		public void Set(ref LogPlayerTickOptions other)
		{
			this.m_ApiVersion = 3;
			this.PlayerHandle = other.PlayerHandle;
			this.PlayerPosition = other.PlayerPosition;
			this.PlayerViewRotation = other.PlayerViewRotation;
			this.IsPlayerViewZoomed = other.IsPlayerViewZoomed;
			this.PlayerHealth = other.PlayerHealth;
			this.PlayerMovementState = other.PlayerMovementState;
			this.PlayerViewPosition = other.PlayerViewPosition;
		}

		public void Set(ref LogPlayerTickOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 3;
				this.PlayerHandle = other.Value.PlayerHandle;
				this.PlayerPosition = other.Value.PlayerPosition;
				this.PlayerViewRotation = other.Value.PlayerViewRotation;
				this.IsPlayerViewZoomed = other.Value.IsPlayerViewZoomed;
				this.PlayerHealth = other.Value.PlayerHealth;
				this.PlayerMovementState = other.Value.PlayerMovementState;
				this.PlayerViewPosition = other.Value.PlayerViewPosition;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_PlayerHandle);
			Helper.Dispose(ref this.m_PlayerPosition);
			Helper.Dispose(ref this.m_PlayerViewRotation);
			Helper.Dispose(ref this.m_PlayerViewPosition);
		}
	}
}
