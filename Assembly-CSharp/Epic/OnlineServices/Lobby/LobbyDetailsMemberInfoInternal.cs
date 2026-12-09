using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Lobby
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct LobbyDetailsMemberInfoInternal : IGettable<LobbyDetailsMemberInfo>, ISettable<LobbyDetailsMemberInfo>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_UserId;

		private uint m_Platform;

		private int m_AllowsCrossplay;

		public ProductUserId UserId
		{
			get
			{
				ProductUserId productUserId;
				Helper.Get<ProductUserId>(this.m_UserId, out productUserId);
				return productUserId;
			}
			set
			{
				Helper.Set(value, ref this.m_UserId);
			}
		}

		public uint Platform
		{
			get
			{
				return this.m_Platform;
			}
			set
			{
				this.m_Platform = value;
			}
		}

		public bool AllowsCrossplay
		{
			get
			{
				bool flag;
				Helper.Get(this.m_AllowsCrossplay, out flag);
				return flag;
			}
			set
			{
				Helper.Set(value, ref this.m_AllowsCrossplay);
			}
		}

		public void Set(ref LobbyDetailsMemberInfo other)
		{
			this.m_ApiVersion = 1;
			this.UserId = other.UserId;
			this.Platform = other.Platform;
			this.AllowsCrossplay = other.AllowsCrossplay;
		}

		public void Set(ref LobbyDetailsMemberInfo? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.UserId = other.Value.UserId;
				this.Platform = other.Value.Platform;
				this.AllowsCrossplay = other.Value.AllowsCrossplay;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_UserId);
		}

		public void Get(out LobbyDetailsMemberInfo output)
		{
			output = default(LobbyDetailsMemberInfo);
			output.Set(ref this);
		}
	}
}
