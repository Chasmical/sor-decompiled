using System;
using System.Collections.Generic;

namespace Light2D.Examples
{
	public static class SimpleRNGUtils
	{
		public static T RandomElement<T>(this IEnumerable<T> enumerable, Func<T, int> weightFunc, SimpleRNG rand)
		{
			int num = 0;
			T t = default(T);
			foreach (T t2 in enumerable)
			{
				int num2 = weightFunc(t2);
				if (rand.Range(0, num + num2) >= num)
				{
					t = t2;
				}
				num += num2;
			}
			return t;
		}
	}
}
