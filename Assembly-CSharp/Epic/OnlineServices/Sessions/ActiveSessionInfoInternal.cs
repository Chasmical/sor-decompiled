using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Sessions
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct ActiveSessionInfoInternal : IGettable<ActiveSessionInfo>, ISettable<ActiveSessionInfo>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_SessionName;

		private IntPtr m_LocalUserId;

		private OnlineSessionState m_State;

		private IntPtr m_SessionDetails;

		public Utf8String SessionName
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_SessionName, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_SessionName);
			}
		}

		public ProductUserId LocalUserId
		{
			get
			{
				ProductUserId productUserId;
				Helper.Get<ProductUserId>(this.m_LocalUserId, out productUserId);
				return productUserId;
			}
			set
			{
				Helper.Set(value, ref this.m_LocalUserId);
			}
		}

		public OnlineSessionState State
		{
			get
			{
				return this.m_State;
			}
			set
			{
				this.m_State = value;
			}
		}

		public SessionDetailsInfo? SessionDetails
		{
			get
			{
				SessionDetailsInfo? sessionDetailsInfo;
				Helper.Get<SessionDetailsInfoInternal, SessionDetailsInfo>(this.m_SessionDetails, out sessionDetailsInfo);
				return sessionDetailsInfo;
			}
			set
			{
				Helper.Set<SessionDetailsInfo, SessionDetailsInfoInternal>(ref value, ref this.m_SessionDetails);
			}
		}

		public void Set(ref ActiveSessionInfo other)
		{
			this.m_ApiVersion = 1;
			this.SessionName = other.SessionName;
			this.LocalUserId = other.LocalUserId;
			this.State = other.State;
			this.SessionDetails = other.SessionDetails;
		}

		public void Set(ref ActiveSessionInfo? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.SessionName = other.Value.SessionName;
				this.LocalUserId = other.Value.LocalUserId;
				this.State = other.Value.State;
				this.SessionDetails = other.Value.SessionDetails;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_SessionName);
			Helper.Dispose(ref this.m_LocalUserId);
			Helper.Dispose(ref this.m_SessionDetails);
		}

		public void Get(out ActiveSessionInfo output)
		{
			output = default(ActiveSessionInfo);
			output.Set(ref this);
		}
	}
}
