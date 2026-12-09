using System;

namespace Epic.OnlineServices.Leaderboards
{
	public struct OnQueryLeaderboardRanksCompleteCallbackInfo : ICallbackInfo
	{
		public Result ResultCode { readonly get; set; }

		public object ClientData { readonly get; set; }

		public Utf8String LeaderboardId { readonly get; set; }

		public Result? GetResultCode()
		{
			return new Result?(this.ResultCode);
		}

		internal void Set(ref OnQueryLeaderboardRanksCompleteCallbackInfoInternal other)
		{
			this.ResultCode = other.ResultCode;
			this.ClientData = other.ClientData;
			this.LeaderboardId = other.LeaderboardId;
		}
	}
}
