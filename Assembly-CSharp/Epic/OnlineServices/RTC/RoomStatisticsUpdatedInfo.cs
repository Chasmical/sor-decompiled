using System;

namespace Epic.OnlineServices.RTC
{
	public struct RoomStatisticsUpdatedInfo : ICallbackInfo
	{
		public object ClientData { readonly get; set; }

		public ProductUserId LocalUserId { readonly get; set; }

		public Utf8String RoomName { readonly get; set; }

		public Utf8String Statistic { readonly get; set; }

		public Result? GetResultCode()
		{
			return null;
		}

		internal void Set(ref RoomStatisticsUpdatedInfoInternal other)
		{
			this.ClientData = other.ClientData;
			this.LocalUserId = other.LocalUserId;
			this.RoomName = other.RoomName;
			this.Statistic = other.Statistic;
		}
	}
}
