using System;
using System.Collections.Generic;
using Pathfinding.Serialization;
using Pathfinding.Serialization.JsonFx;
using Pathfinding.Util;
using UnityEngine;

namespace Pathfinding
{
	[JsonOptIn]
	public class GridGraph : NavGraph, IUpdatableGraph
	{
		public int width;

		public int depth;

		[JsonMember]
		public float aspectRatio = 1f;

		[JsonMember]
		public float isometricAngle;

		[JsonMember]
		public Vector3 rotation;

		public Bounds bounds;

		[JsonMember]
		public Vector3 center;

		[JsonMember]
		public Vector2 unclampedSize;

		[JsonMember]
		public float nodeSize = 1f;

		[JsonMember]
		public GraphCollision collision;

		[JsonMember]
		public float maxClimb = 0.4f;

		[JsonMember]
		public int maxClimbAxis = 1;

		[JsonMember]
		public float maxSlope = 90f;

		[JsonMember]
		public int erodeIterations;

		[JsonMember]
		public bool erosionUseTags;

		[JsonMember]
		public int erosionFirstTag = 1;

		[JsonMember]
		public bool autoLinkGrids;

		[JsonMember]
		public float autoLinkDistLimit = 10f;

		[JsonMember]
		public NumNeighbours neighbours = NumNeighbours.Eight;

		[JsonMember]
		public bool cutCorners = true;

		[JsonMember]
		public float penaltyPositionOffset;

		[JsonMember]
		public bool penaltyPosition;

		[JsonMember]
		public float penaltyPositionFactor = 1f;

		[JsonMember]
		public bool penaltyAngle;

		[JsonMember]
		public float penaltyAngleFactor = 100f;

		[JsonMember]
		public float penaltyAnglePower = 1f;

		public Vector2 size;

		[NonSerialized]
		public readonly int[] neighbourOffsets = new int[8];

		[NonSerialized]
		public readonly uint[] neighbourCosts = new uint[8];

		[NonSerialized]
		public readonly int[] neighbourXOffsets = new int[8];

		[NonSerialized]
		public readonly int[] neighbourZOffsets = new int[8];

		public const int getNearestForceOverlap = 2;

		public Matrix4x4 boundsMatrix;

		public Matrix4x4 boundsMatrix2;

		public int scans;

		public GridNode[] nodes;

		[NonSerialized]
		protected int[] corners;

		public GridGraph()
		{
			this.unclampedSize = new Vector2(10f, 10f);
			this.nodeSize = 1f;
			this.collision = new GraphCollision();
		}

		public override void OnDestroy()
		{
			base.OnDestroy();
			this.RemoveGridGraphFromStatic();
		}

		public void RemoveGridGraphFromStatic()
		{
			GridNode.SetGridGraph(AstarPath.active.astarData.GetGraphIndex(this), null);
		}

		public virtual bool uniformWidthDepthGrid
		{
			get
			{
				return true;
			}
		}

		public override void GetNodes(GraphNodeDelegateCancelable del)
		{
			if (this.nodes == null)
			{
				return;
			}
			int num = 0;
			while (num < this.nodes.Length && del(this.nodes[num]))
			{
				num++;
			}
		}

		public bool useRaycastNormal
		{
			get
			{
				return Math.Abs(90f - this.maxSlope) > float.Epsilon;
			}
		}

		public Int3 GetNodePosition(int index, int yOffset)
		{
			int num = index / this.Width;
			int num2 = index - num * this.Width;
			return (Int3)this.matrix.MultiplyPoint3x4(new Vector3((float)num2 + 0.5f, (float)yOffset * 0.001f, (float)num + 0.5f));
		}

		public int Width
		{
			get
			{
				return this.width;
			}
			set
			{
				this.width = value;
			}
		}

		public int Depth
		{
			get
			{
				return this.depth;
			}
			set
			{
				this.depth = value;
			}
		}

		public uint GetConnectionCost(int dir)
		{
			return this.neighbourCosts[dir];
		}

		public GridNode GetNodeConnection(GridNode node, int dir)
		{
			if (!node.GetConnectionInternal(dir))
			{
				return null;
			}
			if (!node.EdgeNode)
			{
				return this.nodes[node.NodeInGridIndex + this.neighbourOffsets[dir]];
			}
			int nodeInGridIndex = node.NodeInGridIndex;
			int num = nodeInGridIndex / this.Width;
			int num2 = nodeInGridIndex - num * this.Width;
			return this.GetNodeConnection(nodeInGridIndex, num2, num, dir);
		}

		public bool HasNodeConnection(GridNode node, int dir)
		{
			if (!node.GetConnectionInternal(dir))
			{
				return false;
			}
			if (!node.EdgeNode)
			{
				return true;
			}
			int nodeInGridIndex = node.NodeInGridIndex;
			int num = nodeInGridIndex / this.Width;
			int num2 = nodeInGridIndex - num * this.Width;
			return this.HasNodeConnection(nodeInGridIndex, num2, num, dir);
		}

		public void SetNodeConnection(GridNode node, int dir, bool value)
		{
			int nodeInGridIndex = node.NodeInGridIndex;
			int num = nodeInGridIndex / this.Width;
			int num2 = nodeInGridIndex - num * this.Width;
			this.SetNodeConnection(nodeInGridIndex, num2, num, dir, value);
		}

		private GridNode GetNodeConnection(int index, int x, int z, int dir)
		{
			if (!this.nodes[index].GetConnectionInternal(dir))
			{
				return null;
			}
			int num = x + this.neighbourXOffsets[dir];
			if (num < 0 || num >= this.Width)
			{
				return null;
			}
			int num2 = z + this.neighbourZOffsets[dir];
			if (num2 < 0 || num2 >= this.Depth)
			{
				return null;
			}
			int num3 = index + this.neighbourOffsets[dir];
			return this.nodes[num3];
		}

		public void SetNodeConnection(int index, int x, int z, int dir, bool value)
		{
			this.nodes[index].SetConnectionInternal(dir, value);
		}

		public bool HasNodeConnection(int index, int x, int z, int dir)
		{
			if (!this.nodes[index].GetConnectionInternal(dir))
			{
				return false;
			}
			int num = x + this.neighbourXOffsets[dir];
			if (num < 0 || num >= this.Width)
			{
				return false;
			}
			int num2 = z + this.neighbourZOffsets[dir];
			return num2 >= 0 && num2 < this.Depth;
		}

		public void UpdateSizeFromWidthDepth()
		{
			this.unclampedSize = new Vector2((float)this.width, (float)this.depth) * this.nodeSize;
			this.GenerateMatrix();
		}

		public void GenerateMatrix()
		{
			this.size = this.unclampedSize;
			this.size.x = this.size.x * Mathf.Sign(this.size.x);
			this.size.y = this.size.y * Mathf.Sign(this.size.y);
			this.nodeSize = Mathf.Clamp(this.nodeSize, this.size.x / 1024f, float.PositiveInfinity);
			this.nodeSize = Mathf.Clamp(this.nodeSize, this.size.y / 1024f, float.PositiveInfinity);
			this.size.x = ((this.size.x >= this.nodeSize) ? this.size.x : this.nodeSize);
			this.size.y = ((this.size.y >= this.nodeSize) ? this.size.y : this.nodeSize);
			Matrix4x4 matrix4x = Matrix4x4.TRS(Vector3.zero, Quaternion.Euler(0f, 45f, 0f), Vector3.one);
			matrix4x = Matrix4x4.Scale(new Vector3(Mathf.Cos(0.017453292f * this.isometricAngle), 1f, 1f)) * matrix4x;
			matrix4x = Matrix4x4.TRS(Vector3.zero, Quaternion.Euler(0f, -45f, 0f), Vector3.one) * matrix4x;
			this.boundsMatrix = Matrix4x4.TRS(this.center, Quaternion.Euler(this.rotation), new Vector3(this.aspectRatio, 1f, 1f)) * matrix4x;
			this.width = Mathf.FloorToInt(this.size.x / this.nodeSize);
			this.depth = Mathf.FloorToInt(this.size.y / this.nodeSize);
			if (Mathf.Approximately(this.size.x / this.nodeSize, (float)Mathf.CeilToInt(this.size.x / this.nodeSize)))
			{
				this.width = Mathf.CeilToInt(this.size.x / this.nodeSize);
			}
			if (Mathf.Approximately(this.size.y / this.nodeSize, (float)Mathf.CeilToInt(this.size.y / this.nodeSize)))
			{
				this.depth = Mathf.CeilToInt(this.size.y / this.nodeSize);
			}
			Matrix4x4 matrix4x2 = Matrix4x4.TRS(this.boundsMatrix.MultiplyPoint3x4(-new Vector3(this.size.x, 0f, this.size.y) * 0.5f), Quaternion.Euler(this.rotation), new Vector3(this.nodeSize * this.aspectRatio, 1f, this.nodeSize)) * matrix4x;
			base.SetMatrix(matrix4x2);
		}

		public override NNInfo GetNearest(Vector3 position, NNConstraint constraint, GraphNode hint)
		{
			if (this.nodes == null || this.depth * this.width != this.nodes.Length)
			{
				return default(NNInfo);
			}
			position = this.inverseMatrix.MultiplyPoint3x4(position);
			float num = position.x - 0.5f;
			float num2 = position.z - 0.5f;
			int num3 = Mathf.Clamp(Mathf.RoundToInt(num), 0, this.width - 1);
			int num4 = Mathf.Clamp(Mathf.RoundToInt(num2), 0, this.depth - 1);
			NNInfo nninfo = new NNInfo(this.nodes[num4 * this.width + num3]);
			float y = this.inverseMatrix.MultiplyPoint3x4((Vector3)this.nodes[num4 * this.width + num3].position).y;
			nninfo.clampedPosition = this.matrix.MultiplyPoint3x4(new Vector3(Mathf.Clamp(num, (float)num3 - 0.5f, (float)num3 + 0.5f) + 0.5f, y, Mathf.Clamp(num2, (float)num4 - 0.5f, (float)num4 + 0.5f) + 0.5f));
			return nninfo;
		}

		public override NNInfo GetNearestForce(Vector3 position, NNConstraint constraint)
		{
			if (this.nodes == null || this.depth * this.width != this.nodes.Length)
			{
				return default(NNInfo);
			}
			Vector3 vector = position;
			position = this.inverseMatrix.MultiplyPoint3x4(position);
			float num = position.x - 0.5f;
			float num2 = position.z - 0.5f;
			int num3 = Mathf.Clamp(Mathf.RoundToInt(num), 0, this.width - 1);
			int num4 = Mathf.Clamp(Mathf.RoundToInt(num2), 0, this.depth - 1);
			GridNode gridNode = this.nodes[num3 + num4 * this.width];
			GridNode gridNode2 = null;
			float num5 = float.PositiveInfinity;
			int num6 = 2;
			Vector3 vector2 = Vector3.zero;
			NNInfo nninfo = new NNInfo(null);
			if (constraint.Suitable(gridNode))
			{
				gridNode2 = gridNode;
				num5 = ((Vector3)gridNode2.position - vector).sqrMagnitude;
				float y = this.inverseMatrix.MultiplyPoint3x4((Vector3)gridNode.position).y;
				vector2 = this.matrix.MultiplyPoint3x4(new Vector3(Mathf.Clamp(num, (float)num3 - 0.5f, (float)num3 + 0.5f) + 0.5f, y, Mathf.Clamp(num2, (float)num4 - 0.5f, (float)num4 + 0.5f) + 0.5f));
			}
			if (gridNode2 != null)
			{
				nninfo.node = gridNode2;
				nninfo.clampedPosition = vector2;
				if (num6 == 0)
				{
					return nninfo;
				}
				num6--;
			}
			float num7 = ((!constraint.constrainDistance) ? float.PositiveInfinity : AstarPath.active.maxNearestNodeDistance);
			float num8 = num7 * num7;
			int num9 = 1;
			while (this.nodeSize * (float)num9 <= num7)
			{
				bool flag = false;
				int i = num4 + num9;
				int num10 = i * this.width;
				int j;
				for (j = num3 - num9; j <= num3 + num9; j++)
				{
					if (j >= 0 && i >= 0 && j < this.width && i < this.depth)
					{
						flag = true;
						if (constraint.Suitable(this.nodes[j + num10]))
						{
							float sqrMagnitude = ((Vector3)this.nodes[j + num10].position - vector).sqrMagnitude;
							if (sqrMagnitude < num5 && sqrMagnitude < num8)
							{
								num5 = sqrMagnitude;
								gridNode2 = this.nodes[j + num10];
								vector2 = this.matrix.MultiplyPoint3x4(new Vector3(Mathf.Clamp(num, (float)j - 0.5f, (float)j + 0.5f) + 0.5f, this.inverseMatrix.MultiplyPoint3x4((Vector3)gridNode2.position).y, Mathf.Clamp(num2, (float)i - 0.5f, (float)i + 0.5f) + 0.5f));
							}
						}
					}
				}
				i = num4 - num9;
				num10 = i * this.width;
				for (j = num3 - num9; j <= num3 + num9; j++)
				{
					if (j >= 0 && i >= 0 && j < this.width && i < this.depth)
					{
						flag = true;
						if (constraint.Suitable(this.nodes[j + num10]))
						{
							float sqrMagnitude2 = ((Vector3)this.nodes[j + num10].position - vector).sqrMagnitude;
							if (sqrMagnitude2 < num5 && sqrMagnitude2 < num8)
							{
								num5 = sqrMagnitude2;
								gridNode2 = this.nodes[j + num10];
								vector2 = this.matrix.MultiplyPoint3x4(new Vector3(Mathf.Clamp(num, (float)j - 0.5f, (float)j + 0.5f) + 0.5f, this.inverseMatrix.MultiplyPoint3x4((Vector3)gridNode2.position).y, Mathf.Clamp(num2, (float)i - 0.5f, (float)i + 0.5f) + 0.5f));
							}
						}
					}
				}
				j = num3 - num9;
				i = num4 - num9 + 1;
				for (i = num4 - num9 + 1; i <= num4 + num9 - 1; i++)
				{
					if (j >= 0 && i >= 0 && j < this.width && i < this.depth)
					{
						flag = true;
						if (constraint.Suitable(this.nodes[j + i * this.width]))
						{
							float sqrMagnitude3 = ((Vector3)this.nodes[j + i * this.width].position - vector).sqrMagnitude;
							if (sqrMagnitude3 < num5 && sqrMagnitude3 < num8)
							{
								num5 = sqrMagnitude3;
								gridNode2 = this.nodes[j + i * this.width];
								vector2 = this.matrix.MultiplyPoint3x4(new Vector3(Mathf.Clamp(num, (float)j - 0.5f, (float)j + 0.5f) + 0.5f, this.inverseMatrix.MultiplyPoint3x4((Vector3)gridNode2.position).y, Mathf.Clamp(num2, (float)i - 0.5f, (float)i + 0.5f) + 0.5f));
							}
						}
					}
				}
				j = num3 + num9;
				for (i = num4 - num9 + 1; i <= num4 + num9 - 1; i++)
				{
					if (j >= 0 && i >= 0 && j < this.width && i < this.depth)
					{
						flag = true;
						if (constraint.Suitable(this.nodes[j + i * this.width]))
						{
							float sqrMagnitude4 = ((Vector3)this.nodes[j + i * this.width].position - vector).sqrMagnitude;
							if (sqrMagnitude4 < num5 && sqrMagnitude4 < num8)
							{
								num5 = sqrMagnitude4;
								gridNode2 = this.nodes[j + i * this.width];
								vector2 = this.matrix.MultiplyPoint3x4(new Vector3(Mathf.Clamp(num, (float)j - 0.5f, (float)j + 0.5f) + 0.5f, this.inverseMatrix.MultiplyPoint3x4((Vector3)gridNode2.position).y, Mathf.Clamp(num2, (float)i - 0.5f, (float)i + 0.5f) + 0.5f));
							}
						}
					}
				}
				if (gridNode2 != null)
				{
					if (num6 == 0)
					{
						nninfo.node = gridNode2;
						nninfo.clampedPosition = vector2;
						return nninfo;
					}
					num6--;
				}
				if (!flag)
				{
					nninfo.node = gridNode2;
					nninfo.clampedPosition = vector2;
					return nninfo;
				}
				num9++;
			}
			nninfo.node = gridNode2;
			nninfo.clampedPosition = vector2;
			return nninfo;
		}

		public virtual void SetUpOffsetsAndCosts()
		{
			this.neighbourOffsets[0] = -this.width;
			this.neighbourOffsets[1] = 1;
			this.neighbourOffsets[2] = this.width;
			this.neighbourOffsets[3] = -1;
			this.neighbourOffsets[4] = -this.width + 1;
			this.neighbourOffsets[5] = this.width + 1;
			this.neighbourOffsets[6] = this.width - 1;
			this.neighbourOffsets[7] = -this.width - 1;
			uint num = (uint)Mathf.RoundToInt(this.nodeSize * 1000f);
			uint num2 = (uint)Mathf.RoundToInt(this.nodeSize * Mathf.Sqrt(2f) * 1000f);
			this.neighbourCosts[0] = num;
			this.neighbourCosts[1] = num;
			this.neighbourCosts[2] = num;
			this.neighbourCosts[3] = num;
			this.neighbourCosts[4] = num2;
			this.neighbourCosts[5] = num2;
			this.neighbourCosts[6] = num2;
			this.neighbourCosts[7] = num2;
			this.neighbourXOffsets[0] = 0;
			this.neighbourXOffsets[1] = 1;
			this.neighbourXOffsets[2] = 0;
			this.neighbourXOffsets[3] = -1;
			this.neighbourXOffsets[4] = 1;
			this.neighbourXOffsets[5] = 1;
			this.neighbourXOffsets[6] = -1;
			this.neighbourXOffsets[7] = -1;
			this.neighbourZOffsets[0] = -1;
			this.neighbourZOffsets[1] = 0;
			this.neighbourZOffsets[2] = 1;
			this.neighbourZOffsets[3] = 0;
			this.neighbourZOffsets[4] = -1;
			this.neighbourZOffsets[5] = 1;
			this.neighbourZOffsets[6] = 1;
			this.neighbourZOffsets[7] = -1;
		}

		public override void ScanInternal(OnScanStatus statusCallback)
		{
			AstarPath.OnPostScan = (OnScanDelegate)Delegate.Combine(AstarPath.OnPostScan, new OnScanDelegate(this.OnPostScan));
			this.scans++;
			if (this.nodeSize <= 0f)
			{
				return;
			}
			this.GenerateMatrix();
			if (this.width > 1024 || this.depth > 1024)
			{
				Debug.LogError("One of the grid's sides is longer than 1024 nodes");
				return;
			}
			this.SetUpOffsetsAndCosts();
			int graphIndex = AstarPath.active.astarData.GetGraphIndex(this);
			GridNode.SetGridGraph(graphIndex, this);
			this.nodes = new GridNode[this.width * this.depth];
			for (int i = 0; i < this.nodes.Length; i++)
			{
				this.nodes[i] = new GridNode(this.active);
				this.nodes[i].GraphIndex = (uint)graphIndex;
			}
			if (this.collision == null)
			{
				this.collision = new GraphCollision();
			}
			this.collision.Initialize(this.matrix, this.nodeSize);
			for (int j = 0; j < this.depth; j++)
			{
				for (int k = 0; k < this.width; k++)
				{
					GridNode gridNode = this.nodes[j * this.width + k];
					gridNode.NodeInGridIndex = j * this.width + k;
					this.UpdateNodePositionCollision(gridNode, k, j, true);
				}
			}
			for (int l = 0; l < this.depth; l++)
			{
				for (int m = 0; m < this.width; m++)
				{
					GridNode gridNode2 = this.nodes[l * this.width + m];
					this.CalculateConnections(this.nodes, m, l, gridNode2);
				}
			}
			this.ErodeWalkableArea();
		}

		public virtual void UpdateNodePositionCollision(GridNode node, int x, int z, bool resetPenalty = true)
		{
			node.position = this.GetNodePosition(node.NodeInGridIndex, 0);
			bool flag = true;
			RaycastHit raycastHit;
			Vector3 vector = this.collision.CheckHeight((Vector3)node.position, out raycastHit, out flag);
			node.position = (Int3)vector;
			if (resetPenalty)
			{
				node.Penalty = this.initialPenalty;
			}
			if (this.penaltyPosition && resetPenalty)
			{
				node.Penalty += (uint)Mathf.RoundToInt(((float)node.position.y - this.penaltyPositionOffset) * this.penaltyPositionFactor);
			}
			if (flag && this.useRaycastNormal && this.collision.heightCheck && raycastHit.normal != Vector3.zero)
			{
				float num = Vector3.Dot(raycastHit.normal.normalized, this.collision.up);
				if (Mathf.Abs(1f - this.collision.up.magnitude) > 0.1f)
				{
					Debug.Log("HI");
				}
				if (this.penaltyAngle && resetPenalty)
				{
					node.Penalty += (uint)Mathf.RoundToInt((1f - Mathf.Pow(num, this.penaltyAnglePower)) * this.penaltyAngleFactor);
				}
				float num2 = Mathf.Cos(this.maxSlope * 0.017453292f);
				if (num < num2)
				{
					flag = false;
				}
			}
			if (flag)
			{
				node.Walkable = this.collision.Check((Vector3)node.position);
			}
			else
			{
				node.Walkable = flag;
			}
			node.WalkableErosion = node.Walkable;
		}

		public virtual void ErodeWalkableArea()
		{
			this.ErodeWalkableArea(0, 0, this.Width, this.Depth);
		}

		public virtual void ErodeWalkableArea(int xmin, int zmin, int xmax, int zmax)
		{
			xmin = ((xmin >= 0) ? ((xmin <= this.Width) ? xmin : this.Width) : 0);
			xmax = ((xmax >= 0) ? ((xmax <= this.Width) ? xmax : this.Width) : 0);
			zmin = ((zmin >= 0) ? ((zmin <= this.Depth) ? zmin : this.Depth) : 0);
			zmax = ((zmax >= 0) ? ((zmax <= this.Depth) ? zmax : this.Depth) : 0);
			if (!this.erosionUseTags)
			{
				for (int i = 0; i < this.erodeIterations; i++)
				{
					for (int j = zmin; j < zmax; j++)
					{
						for (int k = xmin; k < xmax; k++)
						{
							GridNode gridNode = this.nodes[j * this.Width + k];
							if (gridNode.Walkable)
							{
								bool flag = false;
								for (int l = 0; l < 4; l++)
								{
									if (!this.HasNodeConnection(gridNode, l))
									{
										flag = true;
										break;
									}
								}
								if (flag)
								{
									gridNode.Walkable = false;
								}
							}
						}
					}
					for (int m = zmin; m < zmax; m++)
					{
						for (int n = xmin; n < xmax; n++)
						{
							GridNode gridNode2 = this.nodes[m * this.Width + n];
							this.CalculateConnections(this.nodes, n, m, gridNode2);
						}
					}
				}
			}
			else
			{
				if (this.erodeIterations + this.erosionFirstTag > 31)
				{
					Debug.LogError(string.Concat(new object[] { "Too few tags available for ", this.erodeIterations, " erode iterations and starting with tag ", this.erosionFirstTag, " (erodeIterations+erosionFirstTag > 31)" }));
					return;
				}
				if (this.erosionFirstTag <= 0)
				{
					Debug.LogError("First erosion tag must be greater or equal to 1");
					return;
				}
				for (int num = 0; num < this.erodeIterations; num++)
				{
					for (int num2 = zmin; num2 < zmax; num2++)
					{
						for (int num3 = xmin; num3 < xmax; num3++)
						{
							GridNode gridNode3 = this.nodes[num2 * this.width + num3];
							if (gridNode3.Walkable && (ulong)gridNode3.Tag >= (ulong)((long)this.erosionFirstTag) && (ulong)gridNode3.Tag < (ulong)((long)(this.erosionFirstTag + num)))
							{
								for (int num4 = 0; num4 < 4; num4++)
								{
									GridNode nodeConnection = this.GetNodeConnection(gridNode3, num4);
									if (nodeConnection != null)
									{
										uint tag = nodeConnection.Tag;
										if ((ulong)tag > (ulong)((long)(this.erosionFirstTag + num)) || (ulong)tag < (ulong)((long)this.erosionFirstTag))
										{
											nodeConnection.Tag = (uint)(this.erosionFirstTag + num);
										}
									}
								}
							}
							else if (gridNode3.Walkable && num == 0)
							{
								bool flag2 = false;
								for (int num5 = 0; num5 < 4; num5++)
								{
									if (!this.HasNodeConnection(gridNode3, num5))
									{
										flag2 = true;
										break;
									}
								}
								if (flag2)
								{
									gridNode3.Tag = (uint)(this.erosionFirstTag + num);
								}
							}
						}
					}
				}
			}
		}

		public virtual bool IsValidConnection(GridNode n1, GridNode n2)
		{
			return n1.Walkable && n2.Walkable && (this.maxClimb == 0f || (float)Mathf.Abs(n1.position[this.maxClimbAxis] - n2.position[this.maxClimbAxis]) <= this.maxClimb * 1000f);
		}

		public static void CalculateConnections(GridNode node)
		{
			GridGraph gridGraph = AstarData.GetGraph(node) as GridGraph;
			if (gridGraph != null)
			{
				int nodeInGridIndex = node.NodeInGridIndex;
				int num = nodeInGridIndex % gridGraph.width;
				int num2 = nodeInGridIndex / gridGraph.width;
				gridGraph.CalculateConnections(gridGraph.nodes, num, num2, node);
			}
		}

		public virtual void CalculateConnections(GridNode[] nodes, int x, int z, GridNode node)
		{
			node.ResetConnectionsInternal();
			if (!node.Walkable)
			{
				return;
			}
			int nodeInGridIndex = node.NodeInGridIndex;
			if (this.corners == null)
			{
				this.corners = new int[4];
			}
			else
			{
				for (int i = 0; i < 4; i++)
				{
					this.corners[i] = 0;
				}
			}
			int j = 0;
			int num = 3;
			while (j < 4)
			{
				int num2 = x + this.neighbourXOffsets[j];
				int num3 = z + this.neighbourZOffsets[j];
				if (num2 >= 0 && num3 >= 0 && num2 < this.width && num3 < this.depth)
				{
					GridNode gridNode = nodes[nodeInGridIndex + this.neighbourOffsets[j]];
					if (this.IsValidConnection(node, gridNode))
					{
						node.SetConnectionInternal(j, true);
						this.corners[j]++;
						this.corners[num]++;
					}
					else
					{
						node.SetConnectionInternal(j, false);
					}
				}
				num = j;
				j++;
			}
			if (this.neighbours == NumNeighbours.Eight)
			{
				if (this.cutCorners)
				{
					for (int k = 0; k < 4; k++)
					{
						if (this.corners[k] >= 1)
						{
							int num4 = x + this.neighbourXOffsets[k + 4];
							int num5 = z + this.neighbourZOffsets[k + 4];
							if (num4 >= 0 && num5 >= 0 && num4 < this.width && num5 < this.depth)
							{
								GridNode gridNode2 = nodes[nodeInGridIndex + this.neighbourOffsets[k + 4]];
								node.SetConnectionInternal(k + 4, this.IsValidConnection(node, gridNode2));
							}
						}
					}
				}
				else
				{
					for (int l = 0; l < 4; l++)
					{
						if (this.corners[l] == 2)
						{
							GridNode gridNode3 = nodes[nodeInGridIndex + this.neighbourOffsets[l + 4]];
							node.SetConnectionInternal(l + 4, this.IsValidConnection(node, gridNode3));
						}
					}
				}
			}
		}

		public void OnPostScan(AstarPath script)
		{
			AstarPath.OnPostScan = (OnScanDelegate)Delegate.Remove(AstarPath.OnPostScan, new OnScanDelegate(this.OnPostScan));
			if (!this.autoLinkGrids || this.autoLinkDistLimit <= 0f)
			{
				return;
			}
			throw new NotSupportedException();
		}

		public override void OnDrawGizmos(bool drawNodes)
		{
			Gizmos.matrix = this.boundsMatrix;
			Gizmos.color = Color.white;
			Gizmos.DrawWireCube(Vector3.zero, new Vector3(this.size.x, 0f, this.size.y));
			Gizmos.matrix = Matrix4x4.identity;
			if (!drawNodes)
			{
				return;
			}
			if (this.nodes == null || this.depth * this.width != this.nodes.Length)
			{
				return;
			}
			PathHandler debugPathData = AstarPath.active.debugPathData;
			for (int i = 0; i < this.depth; i++)
			{
				for (int j = 0; j < this.width; j++)
				{
					GridNode gridNode = this.nodes[i * this.width + j];
					if (gridNode.Walkable)
					{
						Gizmos.color = this.NodeColor(gridNode, AstarPath.active.debugPathData);
						if (AstarPath.active.showSearchTree && debugPathData != null)
						{
							if (base.InSearchTree(gridNode, AstarPath.active.debugPath))
							{
								PathNode pathNode = debugPathData.GetPathNode(gridNode);
								if (pathNode != null && pathNode.parent != null)
								{
									Gizmos.DrawLine((Vector3)gridNode.position, (Vector3)pathNode.parent.node.position);
								}
							}
						}
						else
						{
							for (int k = 0; k < 8; k++)
							{
								GridNode nodeConnection = this.GetNodeConnection(gridNode, k);
								if (nodeConnection != null)
								{
									Gizmos.DrawLine((Vector3)gridNode.position, (Vector3)nodeConnection.position);
								}
							}
						}
					}
				}
			}
		}

		public void GetBoundsMinMax(Bounds b, Matrix4x4 matrix, out Vector3 min, out Vector3 max)
		{
			Vector3[] array = new Vector3[]
			{
				matrix.MultiplyPoint3x4(b.center + new Vector3(b.extents.x, b.extents.y, b.extents.z)),
				matrix.MultiplyPoint3x4(b.center + new Vector3(b.extents.x, b.extents.y, -b.extents.z)),
				matrix.MultiplyPoint3x4(b.center + new Vector3(b.extents.x, -b.extents.y, b.extents.z)),
				matrix.MultiplyPoint3x4(b.center + new Vector3(b.extents.x, -b.extents.y, -b.extents.z)),
				matrix.MultiplyPoint3x4(b.center + new Vector3(-b.extents.x, b.extents.y, b.extents.z)),
				matrix.MultiplyPoint3x4(b.center + new Vector3(-b.extents.x, b.extents.y, -b.extents.z)),
				matrix.MultiplyPoint3x4(b.center + new Vector3(-b.extents.x, -b.extents.y, b.extents.z)),
				matrix.MultiplyPoint3x4(b.center + new Vector3(-b.extents.x, -b.extents.y, -b.extents.z))
			};
			min = array[0];
			max = array[0];
			for (int i = 1; i < 8; i++)
			{
				min = Vector3.Min(min, array[i]);
				max = Vector3.Max(max, array[i]);
			}
		}

		public List<GraphNode> GetNodesInArea(Bounds b)
		{
			return this.GetNodesInArea(b, null);
		}

		public List<GraphNode> GetNodesInArea(GraphUpdateShape shape)
		{
			return this.GetNodesInArea(shape.GetBounds(), shape);
		}

		private List<GraphNode> GetNodesInArea(Bounds b, GraphUpdateShape shape)
		{
			if (this.nodes == null || this.width * this.depth != this.nodes.Length)
			{
				return null;
			}
			List<GraphNode> list = ListPool<GraphNode>.Claim();
			Vector3 vector;
			Vector3 vector2;
			this.GetBoundsMinMax(b, this.inverseMatrix, out vector, out vector2);
			int num = Mathf.RoundToInt(vector.x - 0.5f);
			int num2 = Mathf.RoundToInt(vector2.x - 0.5f);
			int num3 = Mathf.RoundToInt(vector.z - 0.5f);
			int num4 = Mathf.RoundToInt(vector2.z - 0.5f);
			IntRect intRect = new IntRect(num, num3, num2, num4);
			IntRect intRect2 = new IntRect(0, 0, this.width - 1, this.depth - 1);
			IntRect intRect3 = IntRect.Intersection(intRect, intRect2);
			for (int i = intRect3.xmin; i <= intRect3.xmax; i++)
			{
				for (int j = intRect3.ymin; j <= intRect3.ymax; j++)
				{
					int num5 = j * this.width + i;
					GraphNode graphNode = this.nodes[num5];
					if (b.Contains((Vector3)graphNode.position) && (shape == null || shape.Contains((Vector3)graphNode.position)))
					{
						list.Add(graphNode);
					}
				}
			}
			return list;
		}

		public GraphUpdateThreading CanUpdateAsync(GraphUpdateObject o)
		{
			return GraphUpdateThreading.UnityThread;
		}

		public void UpdateAreaInit(GraphUpdateObject o)
		{
		}

		public void UpdateArea(GraphUpdateObject o)
		{
			if (this.nodes == null || this.nodes.Length != this.width * this.depth)
			{
				Debug.LogWarning("The Grid Graph is not scanned, cannot update area ");
				return;
			}
			Bounds bounds = o.bounds;
			Vector3 vector;
			Vector3 vector2;
			this.GetBoundsMinMax(bounds, this.inverseMatrix, out vector, out vector2);
			int num = Mathf.RoundToInt(vector.x - 0.5f);
			int num2 = Mathf.RoundToInt(vector2.x - 0.5f);
			int num3 = Mathf.RoundToInt(vector.z - 0.5f);
			int num4 = Mathf.RoundToInt(vector2.z - 0.5f);
			IntRect intRect = new IntRect(num, num3, num2, num4);
			IntRect intRect2 = intRect;
			IntRect intRect3 = new IntRect(0, 0, this.width - 1, this.depth - 1);
			IntRect intRect4 = intRect;
			int num5 = ((!o.updateErosion) ? 0 : this.erodeIterations);
			bool flag = o.updatePhysics || o.modifyWalkability;
			if (o.updatePhysics && !o.modifyWalkability && this.collision.collisionCheck)
			{
				Vector3 vector3 = new Vector3(this.collision.diameter, 0f, this.collision.diameter) * 0.5f;
				vector -= vector3 * 1.02f;
				vector2 += vector3 * 1.02f;
				intRect4 = new IntRect(Mathf.RoundToInt(vector.x - 0.5f), Mathf.RoundToInt(vector.z - 0.5f), Mathf.RoundToInt(vector2.x - 0.5f), Mathf.RoundToInt(vector2.z - 0.5f));
				intRect2 = IntRect.Union(intRect4, intRect2);
			}
			if (flag || num5 > 0)
			{
				intRect2 = intRect2.Expand(num5 + 1);
			}
			IntRect intRect5 = IntRect.Intersection(intRect2, intRect3);
			for (int i = intRect5.xmin; i <= intRect5.xmax; i++)
			{
				for (int j = intRect5.ymin; j <= intRect5.ymax; j++)
				{
					o.WillUpdateNode(this.nodes[j * this.width + i]);
				}
			}
			if (o.updatePhysics && !o.modifyWalkability)
			{
				this.collision.Initialize(this.matrix, this.nodeSize);
				intRect5 = IntRect.Intersection(intRect4, intRect3);
				for (int k = intRect5.xmin; k <= intRect5.xmax; k++)
				{
					for (int l = intRect5.ymin; l <= intRect5.ymax; l++)
					{
						int num6 = l * this.width + k;
						GridNode gridNode = this.nodes[num6];
						this.UpdateNodePositionCollision(gridNode, k, l, o.resetPenaltyOnPhysics);
					}
				}
			}
			intRect5 = IntRect.Intersection(intRect, intRect3);
			for (int m = intRect5.xmin; m <= intRect5.xmax; m++)
			{
				for (int n = intRect5.ymin; n <= intRect5.ymax; n++)
				{
					int num7 = n * this.width + m;
					GridNode gridNode2 = this.nodes[num7];
					if (flag)
					{
						gridNode2.Walkable = gridNode2.WalkableErosion;
						if (o.bounds.Contains((Vector3)gridNode2.position))
						{
							o.Apply(gridNode2);
						}
						gridNode2.WalkableErosion = gridNode2.Walkable;
					}
					else if (o.bounds.Contains((Vector3)gridNode2.position))
					{
						o.Apply(gridNode2);
					}
				}
			}
			if (flag && num5 == 0)
			{
				intRect5 = IntRect.Intersection(intRect2, intRect3);
				for (int num8 = intRect5.xmin; num8 <= intRect5.xmax; num8++)
				{
					for (int num9 = intRect5.ymin; num9 <= intRect5.ymax; num9++)
					{
						int num10 = num9 * this.width + num8;
						GridNode gridNode3 = this.nodes[num10];
						this.CalculateConnections(this.nodes, num8, num9, gridNode3);
					}
				}
			}
			else if (flag && num5 > 0)
			{
				IntRect intRect6 = IntRect.Union(intRect, intRect4).Expand(num5);
				IntRect intRect7 = intRect6.Expand(num5);
				intRect6 = IntRect.Intersection(intRect6, intRect3);
				intRect7 = IntRect.Intersection(intRect7, intRect3);
				for (int num11 = intRect7.xmin; num11 <= intRect7.xmax; num11++)
				{
					for (int num12 = intRect7.ymin; num12 <= intRect7.ymax; num12++)
					{
						int num13 = num12 * this.width + num11;
						GridNode gridNode4 = this.nodes[num13];
						bool walkable = gridNode4.Walkable;
						gridNode4.Walkable = gridNode4.WalkableErosion;
						if (!intRect6.Contains(num11, num12))
						{
							gridNode4.TmpWalkable = walkable;
						}
					}
				}
				for (int num14 = intRect7.xmin; num14 <= intRect7.xmax; num14++)
				{
					for (int num15 = intRect7.ymin; num15 <= intRect7.ymax; num15++)
					{
						int num16 = num15 * this.width + num14;
						GridNode gridNode5 = this.nodes[num16];
						this.CalculateConnections(this.nodes, num14, num15, gridNode5);
					}
				}
				this.ErodeWalkableArea(intRect7.xmin, intRect7.ymin, intRect7.xmax + 1, intRect7.ymax + 1);
				for (int num17 = intRect7.xmin; num17 <= intRect7.xmax; num17++)
				{
					for (int num18 = intRect7.ymin; num18 <= intRect7.ymax; num18++)
					{
						if (!intRect6.Contains(num17, num18))
						{
							int num19 = num18 * this.width + num17;
							GridNode gridNode6 = this.nodes[num19];
							gridNode6.Walkable = gridNode6.TmpWalkable;
						}
					}
				}
				for (int num20 = intRect7.xmin; num20 <= intRect7.xmax; num20++)
				{
					for (int num21 = intRect7.ymin; num21 <= intRect7.ymax; num21++)
					{
						int num22 = num21 * this.width + num20;
						GridNode gridNode7 = this.nodes[num22];
						this.CalculateConnections(this.nodes, num20, num21, gridNode7);
					}
				}
			}
		}

		public bool CheckConnection(GridNode node, int dir)
		{
			if (this.neighbours == NumNeighbours.Eight)
			{
				return this.HasNodeConnection(node, dir);
			}
			int num = (dir - 4 - 1) & 3;
			int num2 = (dir - 4 + 1) & 3;
			if (!this.HasNodeConnection(node, num) || !this.HasNodeConnection(node, num2))
			{
				return false;
			}
			GridNode gridNode = this.nodes[node.NodeInGridIndex + this.neighbourOffsets[num]];
			GridNode gridNode2 = this.nodes[node.NodeInGridIndex + this.neighbourOffsets[num2]];
			return gridNode.Walkable && gridNode2.Walkable && this.HasNodeConnection(gridNode2, num) && this.HasNodeConnection(gridNode, num2);
		}

		public override void SerializeExtraInfo(GraphSerializationContext ctx)
		{
			if (this.nodes == null)
			{
				ctx.writer.Write(-1);
				return;
			}
			ctx.writer.Write(this.nodes.Length);
			for (int i = 0; i < this.nodes.Length; i++)
			{
				this.nodes[i].SerializeNode(ctx);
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
			this.nodes = new GridNode[num];
			for (int i = 0; i < this.nodes.Length; i++)
			{
				this.nodes[i] = new GridNode(this.active);
				this.nodes[i].DeserializeNode(ctx);
			}
		}

		public override void PostDeserialization()
		{
			this.GenerateMatrix();
			this.SetUpOffsetsAndCosts();
			if (this.nodes == null || this.nodes.Length == 0)
			{
				return;
			}
			if (this.width * this.depth != this.nodes.Length)
			{
				Debug.LogWarning("Node data did not match with bounds data. Probably a change to the bounds/width/depth data was made after scanning the graph just prior to saving it. Nodes will be discarded");
				this.nodes = new GridNode[0];
				return;
			}
			GridNode.SetGridGraph(AstarPath.active.astarData.GetGraphIndex(this), this);
			for (int i = 0; i < this.depth; i++)
			{
				for (int j = 0; j < this.width; j++)
				{
					GridNode gridNode = this.nodes[i * this.width + j];
					if (gridNode == null)
					{
						Debug.LogError("Deserialization Error : Couldn't cast the node to the appropriate type - GridGenerator. Check the CreateNodes function");
						return;
					}
					gridNode.NodeInGridIndex = i * this.width + j;
				}
			}
		}
	}
}
