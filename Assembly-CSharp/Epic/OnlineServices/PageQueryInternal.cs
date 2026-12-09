using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct PageQueryInternal : IGettable<PageQuery>, ISettable<PageQuery>, IDisposable
	{
		private int m_ApiVersion;

		private int m_StartIndex;

		private int m_MaxCount;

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

		public int MaxCount
		{
			get
			{
				return this.m_MaxCount;
			}
			set
			{
				this.m_MaxCount = value;
			}
		}

		public void Set(ref PageQuery other)
		{
			this.m_ApiVersion = 1;
			this.StartIndex = other.StartIndex;
			this.MaxCount = other.MaxCount;
		}

		public void Set(ref PageQuery? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.StartIndex = other.Value.StartIndex;
				this.MaxCount = other.Value.MaxCount;
			}
		}

		public void Dispose()
		{
		}

		public void Get(out PageQuery output)
		{
			output = default(PageQuery);
			output.Set(ref this);
		}
	}
}
