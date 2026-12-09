using System;
using System.Collections;
using System.Collections.Generic;
using Pathfinding.Serialization;
using Pathfinding.Serialization.JsonFx;
using UnityEngine;

namespace Pathfinding
{
	[JsonOptIn]
	public class PointGraph : NavGraph
	{
		[JsonMember]
		public Transform root;

		[JsonMember]
		public string searchTag;

		[JsonMember]
		public float maxDistance;

		[JsonMember]
		public Vector3 limits;

		[JsonMember]
		public bool raycast = true;

		[JsonMember]
		public bool use2DPhysics;

		[JsonMember]
		public bool thickRaycast;

		[JsonMember]
		public float thickRaycastRadius = 1f;

		[JsonMember]
		public bool recursive = true;

		[JsonMember]
		public bool autoLinkNodes = true;

		[JsonMember]
		public LayerMask mask;

		public PointNode[] nodes;

		public int nodeCount;

		public override void GetNodes(GraphNodeDelegateCancelable del)
		{
			if (this.nodes == null)
			{
				return;
			}
			int num = 0;
			while (num < this.nodeCount && del(this.nodes[num]))
			{
				num++;
			}
		}

		public override NNInfo GetNearest(Vector3 position, NNConstraint constraint, GraphNode hint)
		{
			return this.GetNearestForce(position, constraint);
		}

		public override NNInfo GetNearestForce(Vector3 position, NNConstraint constraint)
		{
			if (this.nodes == null)
			{
				return default(NNInfo);
			}
			float num = ((!constraint.constrainDistance) ? float.PositiveInfinity : AstarPath.active.maxNearestNodeDistanceSqr);
			float num2 = float.PositiveInfinity;
			GraphNode graphNode = null;
			float num3 = float.PositiveInfinity;
			GraphNode graphNode2 = null;
			for (int i = 0; i < this.nodeCount; i++)
			{
				PointNode pointNode = this.nodes[i];
				float sqrMagnitude = (position - (Vector3)pointNode.position).sqrMagnitude;
				if (sqrMagnitude < num2)
				{
					num2 = sqrMagnitude;
					graphNode = pointNode;
				}
				if (constraint == null || (sqrMagnitude < num3 && sqrMagnitude < num && constraint.Suitable(pointNode)))
				{
					num3 = sqrMagnitude;
					graphNode2 = pointNode;
				}
			}
			NNInfo nninfo = new NNInfo(graphNode);
			nninfo.constrainedNode = graphNode2;
			if (graphNode2 != null)
			{
				nninfo.constClampedPosition = (Vector3)graphNode2.position;
			}
			else if (graphNode != null)
			{
				nninfo.constrainedNode = graphNode;
				nninfo.constClampedPosition = (Vector3)graphNode.position;
			}
			return nninfo;
		}

		public PointNode AddNode(Int3 position)
		{
			return this.AddNode<PointNode>(new PointNode(this.active), position);
		}

		public T AddNode<T>(T nd, Int3 position) where T : PointNode
		{
			if (this.nodes == null || this.nodeCount == this.nodes.Length)
			{
				PointNode[] array = new PointNode[(this.nodes == null) ? 4 : Math.Max(this.nodes.Length + 4, this.nodes.Length * 2)];
				for (int i = 0; i < this.nodeCount; i++)
				{
					array[i] = this.nodes[i];
				}
				this.nodes = array;
			}
			nd.SetPosition(position);
			nd.GraphIndex = this.graphIndex;
			nd.Walkable = true;
			this.nodes[this.nodeCount] = nd;
			this.nodeCount++;
			this.AddToLookup(nd);
			return nd;
		}

		public static int CountChildren(Transform tr)
		{
			int num = 0;
			IEnumerator enumerator = tr.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					Transform transform = (Transform)obj;
					num++;
					num += PointGraph.CountChildren(transform);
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
			return num;
		}

		public void AddChildren(ref int c, Transform tr)
		{
			IEnumerator enumerator = tr.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					Transform transform = (Transform)obj;
					this.nodes[c].SetPosition((Int3)transform.position);
					this.nodes[c].Walkable = true;
					this.nodes[c].gameObject = transform.gameObject;
					c++;
					this.AddChildren(ref c, transform);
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

		public void RebuildNodeLookup()
		{
		}

		public void AddToLookup(PointNode node)
		{
		}

		public override void ScanInternal(OnScanStatus statusCallback)
		{
			if (this.root == null)
			{
				GameObject[] array = GameObject.FindGameObjectsWithTag(this.searchTag);
				if (array == null)
				{
					this.nodes = new PointNode[0];
					this.nodeCount = 0;
					return;
				}
				this.nodes = new PointNode[array.Length];
				this.nodeCount = this.nodes.Length;
				for (int i = 0; i < this.nodes.Length; i++)
				{
					this.nodes[i] = new PointNode(this.active);
				}
				for (int j = 0; j < array.Length; j++)
				{
					this.nodes[j].SetPosition((Int3)array[j].transform.position);
					this.nodes[j].Walkable = true;
					this.nodes[j].gameObject = array[j].gameObject;
				}
			}
			else if (!this.recursive)
			{
				this.nodes = new PointNode[this.root.childCount];
				this.nodeCount = this.nodes.Length;
				for (int k = 0; k < this.nodes.Length; k++)
				{
					this.nodes[k] = new PointNode(this.active);
				}
				int num = 0;
				IEnumerator enumerator = this.root.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						Transform transform = (Transform)obj;
						this.nodes[num].SetPosition((Int3)transform.position);
						this.nodes[num].Walkable = true;
						this.nodes[num].gameObject = transform.gameObject;
						num++;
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
			else
			{
				this.nodes = new PointNode[PointGraph.CountChildren(this.root)];
				this.nodeCount = this.nodes.Length;
				for (int l = 0; l < this.nodes.Length; l++)
				{
					this.nodes[l] = new PointNode(this.active);
				}
				int num2 = 0;
				this.AddChildren(ref num2, this.root);
			}
			if (this.maxDistance >= 0f)
			{
				List<PointNode> list = new List<PointNode>(3);
				List<uint> list2 = new List<uint>(3);
				for (int m = 0; m < this.nodes.Length; m++)
				{
					list.Clear();
					list2.Clear();
					PointNode pointNode = this.nodes[m];
					for (int n = 0; n < this.nodes.Length; n++)
					{
						if (m != n)
						{
							PointNode pointNode2 = this.nodes[n];
							float num3 = 0f;
							if (this.IsValidConnection(pointNode, pointNode2, out num3))
							{
								list.Add(pointNode2);
								list2.Add((uint)Mathf.RoundToInt(num3 * 1000f));
							}
						}
					}
					pointNode.connections = list.ToArray();
					pointNode.connectionCosts = list2.ToArray();
				}
			}
		}

		public virtual bool IsValidConnection(GraphNode a, GraphNode b, out float dist)
		{
			dist = 0f;
			if (!a.Walkable || !b.Walkable)
			{
				return false;
			}
			Vector3 vector = (Vector3)(a.position - b.position);
			if ((!Mathf.Approximately(this.limits.x, 0f) && Mathf.Abs(vector.x) > this.limits.x) || (!Mathf.Approximately(this.limits.y, 0f) && Mathf.Abs(vector.y) > this.limits.y) || (!Mathf.Approximately(this.limits.z, 0f) && Mathf.Abs(vector.z) > this.limits.z))
			{
				return false;
			}
			dist = vector.magnitude;
			if (this.maxDistance == 0f || dist < this.maxDistance)
			{
				if (!this.raycast)
				{
					return true;
				}
				Ray ray = new Ray((Vector3)a.position, (Vector3)(b.position - a.position));
				Ray ray2 = new Ray((Vector3)b.position, (Vector3)(a.position - b.position));
				if (this.use2DPhysics)
				{
					if (this.thickRaycast)
					{
						if (!Physics2D.CircleCast(ray.origin, this.thickRaycastRadius, ray.direction, dist, this.mask) && !Physics2D.CircleCast(ray2.origin, this.thickRaycastRadius, ray2.direction, dist, this.mask))
						{
							return true;
						}
					}
					else if (!Physics2D.Linecast((Vector3)a.position, (Vector3)b.position, this.mask) && !Physics2D.Linecast((Vector3)b.position, (Vector3)a.position, this.mask))
					{
						return true;
					}
				}
				else if (this.thickRaycast)
				{
					if (!Physics.SphereCast(ray, this.thickRaycastRadius, dist, this.mask) && !Physics.SphereCast(ray2, this.thickRaycastRadius, dist, this.mask))
					{
						return true;
					}
				}
				else if (!Physics.Linecast((Vector3)a.position, (Vector3)b.position, this.mask) && !Physics.Linecast((Vector3)b.position, (Vector3)a.position, this.mask))
				{
					return true;
				}
			}
			return false;
		}

		public override void PostDeserialization()
		{
			this.RebuildNodeLookup();
		}

		public override void RelocateNodes(Matrix4x4 oldMatrix, Matrix4x4 newMatrix)
		{
			base.RelocateNodes(oldMatrix, newMatrix);
			this.RebuildNodeLookup();
		}

		public override void SerializeExtraInfo(GraphSerializationContext ctx)
		{
			if (this.nodes == null)
			{
				ctx.writer.Write(-1);
			}
			ctx.writer.Write(this.nodeCount);
			for (int i = 0; i < this.nodeCount; i++)
			{
				if (this.nodes[i] == null)
				{
					ctx.writer.Write(-1);
				}
				else
				{
					ctx.writer.Write(0);
					this.nodes[i].SerializeNode(ctx);
				}
			}
		}

		public override void DeserializeExtraInfo(GraphSerializationContext ctx)
		{
			int num = ctx.reader.ReadInt32();
			if (num == -1)
			{
				this.nodes = null;
				return;
			}
			this.nodes = new PointNode[num];
			this.nodeCount = num;
			for (int i = 0; i < this.nodes.Length; i++)
			{
				if (ctx.reader.ReadInt32() != -1)
				{
					this.nodes[i] = new PointNode(this.active);
					this.nodes[i].DeserializeNode(ctx);
				}
			}
		}
	}
}
