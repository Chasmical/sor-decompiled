using System;

namespace Epic.OnlineServices.RTC
{
	public struct AddNotifyRoomStatisticsUpdatedOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		public Utf8String RoomName { readonly get; set; }
	}
}
