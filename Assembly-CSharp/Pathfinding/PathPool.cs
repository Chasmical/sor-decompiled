using System;
using System.Collections.Generic;
using Pathfinding.Util;
using UnityEngine;

namespace Pathfinding
{
	public static class PathPool<T> where T : Path, new()
	{
		private static Stack<T> pool = new Stack<T>();

		private static int totalCreated;

		public static void Recycle(T path)
		{
			object obj = PathPool<T>.pool;
			lock (obj)
			{
				path.recycled = true;
				path.OnEnterPool();
				PathPool<T>.pool.Push(path);
			}
		}

		public static void Warmup(int count, int length)
		{
			ListPool<GraphNode>.Warmup(count, length);
			ListPool<Vector3>.Warmup(count, length);
			Path[] array = new Path[count];
			for (int i = 0; i < count; i++)
			{
				array[i] = PathPool<T>.GetPath();
				array[i].Claim(array);
			}
			for (int j = 0; j < count; j++)
			{
				array[j].Release(array);
			}
		}

		public static int GetTotalCreated()
		{
			return PathPool<T>.totalCreated;
		}

		public static int GetSize()
		{
			return PathPool<T>.pool.Count;
		}

		public static T GetPath()
		{
			object obj = PathPool<T>.pool;
			T t2;
			lock (obj)
			{
				T t;
				if (PathPool<T>.pool.Count > 0)
				{
					t = PathPool<T>.pool.Pop();
				}
				else
				{
					t = new T();
					PathPool<T>.totalCreated++;
				}
				t.recycled = false;
				t.Reset();
				t2 = t;
			}
			return t2;
		}
	}
}
