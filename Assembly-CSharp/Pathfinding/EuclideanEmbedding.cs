using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Pathfinding
{
	[Serializable]
	public class EuclideanEmbedding
	{
		public HeuristicOptimizationMode mode;

		public int seed;

		public Transform pivotPointRoot;

		public int spreadOutCount = 1;

		private uint[] costs = new uint[8];

		private int maxNodeIndex;

		private int pivotCount;

		[NonSerialized]
		public bool dirty;

		private GraphNode[] pivots;

		private uint ra = 12820163U;

		private uint rc = 1140671485U;

		private uint rval;

		private object lockObj = new object();

		public uint GetRandom()
		{
			this.rval = this.ra * this.rval + this.rc;
			return this.rval;
		}

		private void EnsureCapacity(int index)
		{
		}

		public uint GetHeuristic(int nodeIndex1, int nodeIndex2)
		{
			return 0U;
		}

		private void GetClosestWalkableNodesToChildrenRecursively(Transform tr, List<GraphNode> nodes)
		{
			IEnumerator enumerator = tr.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					Transform transform = (Transform)obj;
					NNInfo nearest = AstarPath.active.GetNearest(transform.position, NNConstraint.Default);
					if (nearest.node != null && nearest.node.Walkable)
					{
						nodes.Add(nearest.node);
					}
					this.GetClosestWalkableNodesToChildrenRecursively(tr, nodes);
				}
			}
			finally
			{
				IDisposable disposable;
				if ((disposable = enumerator as IDisposable) != null)
				{
					disposable.Dispose();
				}
			}
		}

		public void RecalculatePivots()
		{
		}

		public void RecalculateCosts()
		{
			this.dirty = false;
		}

		public void OnDrawGizmos()
		{
		}
	}
}
