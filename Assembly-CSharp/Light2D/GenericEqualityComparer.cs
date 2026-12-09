using System;
using System.Collections.Generic;

namespace Light2D
{
	internal class GenericEqualityComparer<T> : IEqualityComparer<T>
	{
		private Func<T, T, bool> distinct;

		private Func<T, int> hash;

		public GenericEqualityComparer(Func<T, T, bool> distinct, Func<T, int> hash)
		{
			this.distinct = distinct;
			this.hash = hash;
		}

		public bool Equals(T x, T y)
		{
			return x == y || (x != null && y != null && this.distinct(x, y));
		}

		public int GetHashCode(T obj)
		{
			return this.hash(obj);
		}
	}
}
