using System;
using System.Collections.Generic;

namespace Light2D
{
	internal class GenericComparer<T> : IComparer<T>
	{
		private Func<T, T, int> comparer;

		public GenericComparer(Func<T, T, int> comparer)
		{
			this.comparer = comparer;
		}

		public int Compare(T x, T y)
		{
			return this.comparer(x, y);
		}
	}
}
