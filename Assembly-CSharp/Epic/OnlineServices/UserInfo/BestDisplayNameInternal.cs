using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.UserInfo
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct BestDisplayNameInternal : IGettable<BestDisplayName>, ISettable<BestDisplayName>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_UserId;

		private IntPtr m_DisplayName;

		private IntPtr m_DisplayNameSanitized;

		private IntPtr m_Nickname;

		private uint m_PlatformType;

		public EpicAccountId UserId
		{
			get
			{
				EpicAccountId epicAccountId;
				Helper.Get<EpicAccountId>(this.m_UserId, out epicAccountId);
				return epicAccountId;
			}
			set
			{
				Helper.Set(value, ref this.m_UserId);
			}
		}

		public Utf8String DisplayName
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_DisplayName, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_DisplayName);
			}
		}

		public Utf8String DisplayNameSanitized
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_DisplayNameSanitized, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_DisplayNameSanitized);
			}
		}

		public Utf8String Nickname
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_Nickname, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_Nickname);
			}
		}

		public uint PlatformType
		{
			get
			{
				return this.m_PlatformType;
			}
			set
			{
				this.m_PlatformType = value;
			}
		}

		public void Set(ref BestDisplayName other)
		{
			this.m_ApiVersion = 1;
			this.UserId = other.UserId;
			this.DisplayName = other.DisplayName;
			this.DisplayNameSanitized = other.DisplayNameSanitized;
			this.Nickname = other.Nickname;
			this.PlatformType = other.PlatformType;
		}

		public void Set(ref BestDisplayName? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.UserId = other.Value.UserId;
				this.DisplayName = other.Value.DisplayName;
				this.DisplayNameSanitized = other.Value.DisplayNameSanitized;
				this.Nickname = other.Value.Nickname;
				this.PlatformType = other.Value.PlatformType;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_UserId);
			Helper.Dispose(ref this.m_DisplayName);
			Helper.Dispose(ref this.m_DisplayNameSanitized);
			Helper.Dispose(ref this.m_Nickname);
		}

		public void Get(out BestDisplayName output)
		{
			output = default(BestDisplayName);
			output.Set(ref this);
		}
	}
}
