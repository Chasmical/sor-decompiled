using System;

namespace Epic.OnlineServices.RTC
{
	public struct SetRoomSettingOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		public Utf8String RoomName { readonly get; set; }

		public Utf8String SettingName { readonly get; set; }

		public Utf8String SettingValue { readonly get; set; }
	}
}
