using System;

namespace Epic.OnlineServices
{
	public struct PageResult
	{
		public int StartIndex { readonly get; set; }

		public int Count { readonly get; set; }

		public int TotalCount { readonly get; set; }

		internal void Set(ref PageResultInternal other)
		{
			this.StartIndex = other.StartIndex;
			this.Count = other.Count;
			this.TotalCount = other.TotalCount;
		}
	}
}
