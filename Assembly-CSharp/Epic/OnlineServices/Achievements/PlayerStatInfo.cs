using System;

namespace Epic.OnlineServices.Achievements
{
	public struct PlayerStatInfo
	{
		public Utf8String Name { readonly get; set; }

		public int CurrentValue { readonly get; set; }

		public int ThresholdValue { readonly get; set; }

		internal void Set(ref PlayerStatInfoInternal other)
		{
			this.Name = other.Name;
			this.CurrentValue = other.CurrentValue;
			this.ThresholdValue = other.ThresholdValue;
		}
	}
}
