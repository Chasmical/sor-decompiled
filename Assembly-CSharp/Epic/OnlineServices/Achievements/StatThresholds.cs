using System;

namespace Epic.OnlineServices.Achievements
{
	public struct StatThresholds
	{
		public Utf8String Name { readonly get; set; }

		public int Threshold { readonly get; set; }

		internal void Set(ref StatThresholdsInternal other)
		{
			this.Name = other.Name;
			this.Threshold = other.Threshold;
		}
	}
}
