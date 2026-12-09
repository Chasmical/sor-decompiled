using System;

namespace Epic.OnlineServices.RTC
{
	public struct SetSettingOptions
	{
		public Utf8String SettingName { readonly get; set; }

		public Utf8String SettingValue { readonly get; set; }
	}
}
