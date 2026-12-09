using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct PageResultInternal : IGettable<PageResult>, ISettable<PageResult>, IDisposable
	{
		private int m_StartIndex;

		private int m_Count;

		private int m_TotalCount;

		public int StartIndex
		{
			get
			{
				return this.m_StartIndex;
			}
			set
			{
				this.m_StartIndex = value;
			}
		}

		public int Count
		{
			get
			{
				return this.m_Count;
			}
			set
			{
				this.m_Count = value;
			}
		}

		public int TotalCount
		{
			get
			{
				return this.m_TotalCount;
			}
			set
			{
				this.m_TotalCount = value;
			}
		}

		public void Set(ref PageResult other)
		{
			this.StartIndex = other.StartIndex;
			this.Count = other.Count;
			this.TotalCount = other.TotalCount;
		}

		public void Set(ref PageResult? other)
		{
			if (other != null)
			{
				this.StartIndex = other.Value.StartIndex;
				this.Count = other.Value.Count;
				this.TotalCount = other.Value.TotalCount;
			}
		}

		public void Dispose()
		{
		}

		public void Get(out PageResult output)
		{
			output = default(PageResult);
			output.Set(ref this);
		}
	}
}
