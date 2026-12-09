using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Leaderboards
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct OnQueryLeaderboardRanksCompleteCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnQueryLeaderboardRanksCompleteCallbackInfo>, ISettable<OnQueryLeaderboardRanksCompleteCallbackInfo>, IDisposable
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_LeaderboardId;

		public Result ResultCode
		{
			get
			{
				return this.m_ResultCode;
			}
			set
			{
				this.m_ResultCode = value;
			}
		}

		public object ClientData
		{
			get
			{
				object obj;
				Helper.Get(this.m_ClientData, out obj);
				return obj;
			}
			set
			{
				Helper.Set(value, ref this.m_ClientData);
			}
		}

		public IntPtr ClientDataAddress
		{
			get
			{
				return this.m_ClientData;
			}
		}

		public Utf8String LeaderboardId
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_LeaderboardId, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_LeaderboardId);
			}
		}

		public void Set(ref OnQueryLeaderboardRanksCompleteCallbackInfo other)
		{
			this.ResultCode = other.ResultCode;
			this.ClientData = other.ClientData;
			this.LeaderboardId = other.LeaderboardId;
		}

		public void Set(ref OnQueryLeaderboardRanksCompleteCallbackInfo? other)
		{
			if (other != null)
			{
				this.ResultCode = other.Value.ResultCode;
				this.ClientData = other.Value.ClientData;
				this.LeaderboardId = other.Value.LeaderboardId;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_ClientData);
			Helper.Dispose(ref this.m_LeaderboardId);
		}

		public void Get(out OnQueryLeaderboardRanksCompleteCallbackInfo output)
		{
			output = default(OnQueryLeaderboardRanksCompleteCallbackInfo);
			output.Set(ref this);
		}
	}
}
