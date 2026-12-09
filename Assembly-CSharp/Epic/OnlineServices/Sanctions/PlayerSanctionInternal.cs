using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Sanctions
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct PlayerSanctionInternal : IGettable<PlayerSanction>, ISettable<PlayerSanction>, IDisposable
	{
		private int m_ApiVersion;

		private long m_TimePlaced;

		private IntPtr m_Action;

		private long m_TimeExpires;

		private IntPtr m_ReferenceId;

		public long TimePlaced
		{
			get
			{
				return this.m_TimePlaced;
			}
			set
			{
				this.m_TimePlaced = value;
			}
		}

		public Utf8String Action
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_Action, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_Action);
			}
		}

		public long TimeExpires
		{
			get
			{
				return this.m_TimeExpires;
			}
			set
			{
				this.m_TimeExpires = value;
			}
		}

		public Utf8String ReferenceId
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_ReferenceId, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_ReferenceId);
			}
		}

		public void Set(ref PlayerSanction other)
		{
			this.m_ApiVersion = 2;
			this.TimePlaced = other.TimePlaced;
			this.Action = other.Action;
			this.TimeExpires = other.TimeExpires;
			this.ReferenceId = other.ReferenceId;
		}

		public void Set(ref PlayerSanction? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 2;
				this.TimePlaced = other.Value.TimePlaced;
				this.Action = other.Value.Action;
				this.TimeExpires = other.Value.TimeExpires;
				this.ReferenceId = other.Value.ReferenceId;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_Action);
			Helper.Dispose(ref this.m_ReferenceId);
		}

		public void Get(out PlayerSanction output)
		{
			output = default(PlayerSanction);
			output.Set(ref this);
		}
	}
}
