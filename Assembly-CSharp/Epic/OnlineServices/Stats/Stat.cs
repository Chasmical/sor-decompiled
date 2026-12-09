using System;

namespace Epic.OnlineServices.Stats
{
	public struct Stat
	{
		public Utf8String Name { readonly get; set; }

		public DateTimeOffset? StartTime { readonly get; set; }

		public DateTimeOffset? EndTime { readonly get; set; }

		public int Value { readonly get; set; }

		internal void Set(ref StatInternal other)
		{
			this.Name = other.Name;
			this.StartTime = other.StartTime;
			this.EndTime = other.EndTime;
			this.Value = other.Value;
		}
	}
}
