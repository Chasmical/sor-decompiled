using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.UI
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct ReportInputStateOptionsInternal : ISettable<ReportInputStateOptions>, IDisposable
	{
		private int m_ApiVersion;

		private InputStateButtonFlags m_ButtonDownFlags;

		private int m_AcceptIsFaceButtonRight;

		private int m_MouseButtonDown;

		private uint m_MousePosX;

		private uint m_MousePosY;

		private uint m_GamepadIndex;

		private float m_LeftStickX;

		private float m_LeftStickY;

		private float m_RightStickX;

		private float m_RightStickY;

		private float m_LeftTrigger;

		private float m_RightTrigger;

		public InputStateButtonFlags ButtonDownFlags
		{
			set
			{
				this.m_ButtonDownFlags = value;
			}
		}

		public bool AcceptIsFaceButtonRight
		{
			set
			{
				Helper.Set(value, ref this.m_AcceptIsFaceButtonRight);
			}
		}

		public bool MouseButtonDown
		{
			set
			{
				Helper.Set(value, ref this.m_MouseButtonDown);
			}
		}

		public uint MousePosX
		{
			set
			{
				this.m_MousePosX = value;
			}
		}

		public uint MousePosY
		{
			set
			{
				this.m_MousePosY = value;
			}
		}

		public uint GamepadIndex
		{
			set
			{
				this.m_GamepadIndex = value;
			}
		}

		public float LeftStickX
		{
			set
			{
				this.m_LeftStickX = value;
			}
		}

		public float LeftStickY
		{
			set
			{
				this.m_LeftStickY = value;
			}
		}

		public float RightStickX
		{
			set
			{
				this.m_RightStickX = value;
			}
		}

		public float RightStickY
		{
			set
			{
				this.m_RightStickY = value;
			}
		}

		public float LeftTrigger
		{
			set
			{
				this.m_LeftTrigger = value;
			}
		}

		public float RightTrigger
		{
			set
			{
				this.m_RightTrigger = value;
			}
		}

		public void Set(ref ReportInputStateOptions other)
		{
			this.m_ApiVersion = 2;
			this.ButtonDownFlags = other.ButtonDownFlags;
			this.AcceptIsFaceButtonRight = other.AcceptIsFaceButtonRight;
			this.MouseButtonDown = other.MouseButtonDown;
			this.MousePosX = other.MousePosX;
			this.MousePosY = other.MousePosY;
			this.GamepadIndex = other.GamepadIndex;
			this.LeftStickX = other.LeftStickX;
			this.LeftStickY = other.LeftStickY;
			this.RightStickX = other.RightStickX;
			this.RightStickY = other.RightStickY;
			this.LeftTrigger = other.LeftTrigger;
			this.RightTrigger = other.RightTrigger;
		}

		public void Set(ref ReportInputStateOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 2;
				this.ButtonDownFlags = other.Value.ButtonDownFlags;
				this.AcceptIsFaceButtonRight = other.Value.AcceptIsFaceButtonRight;
				this.MouseButtonDown = other.Value.MouseButtonDown;
				this.MousePosX = other.Value.MousePosX;
				this.MousePosY = other.Value.MousePosY;
				this.GamepadIndex = other.Value.GamepadIndex;
				this.LeftStickX = other.Value.LeftStickX;
				this.LeftStickY = other.Value.LeftStickY;
				this.RightStickX = other.Value.RightStickX;
				this.RightStickY = other.Value.RightStickY;
				this.LeftTrigger = other.Value.LeftTrigger;
				this.RightTrigger = other.Value.RightTrigger;
			}
		}

		public void Dispose()
		{
		}
	}
}
