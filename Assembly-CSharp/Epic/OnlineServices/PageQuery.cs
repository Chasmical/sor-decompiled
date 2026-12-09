using System;

namespace Epic.OnlineServices
{
	public struct PageQuery
	{
		public int StartIndex { readonly get; set; }

		public int MaxCount { readonly get; set; }

		internal void Set(ref PageQueryInternal other)
		{
			this.StartIndex = other.StartIndex;
			this.MaxCount = other.MaxCount;
		}
	}
}
