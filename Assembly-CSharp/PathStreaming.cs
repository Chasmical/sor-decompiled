using System;
using System.Collections;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;

public class PathStreaming : MonoBehaviour
{
	public bool[] updatingGraph;

	private GameController gc;

	private GridGraph graph;

	private GridNodeBase[] buffer;

	public List<GridGraph> gridGraphList = new List<GridGraph>();

	public List<GraphMask> graphMaskList = new List<GraphMask>();

	private void Start()
	{
		this.gc = GameController.gameController;
		if (this.gc.debugMode)
		{
			this.SetAstarGraphs(false);
		}
	}

	public void SetAstarGraphs(bool isClient)
	{
		if (this.gc.streamingWorld)
		{
			if (this.gc.streamingWorld && AstarPath.active.graphs.Length > 1)
			{
				this.updatingGraph = new bool[4];
				this.graphMaskList.Add(GraphMask.FromGraph(AstarPath.active.graphs[0]));
				this.gridGraphList.Add((GridGraph)AstarPath.active.graphs[0]);
				if (!this.gc.sessionDataBig.coopMode && !this.gc.sessionDataBig.fourPlayerMode && (!this.gc.multiplayerMode || isClient))
				{
					AstarPath.active.data.RemoveGraph(AstarPath.active.graphs[1]);
				}
				else
				{
					this.graphMaskList.Add(GraphMask.FromGraph(AstarPath.active.graphs[1]));
					this.gridGraphList.Add((GridGraph)AstarPath.active.graphs[1]);
				}
				if (!this.gc.sessionDataBig.fourPlayerMode && (!this.gc.multiplayerMode || isClient))
				{
					AstarPath.active.data.RemoveGraph(AstarPath.active.graphs[2]);
				}
				else
				{
					this.graphMaskList.Add(GraphMask.FromGraph(AstarPath.active.graphs[2]));
					this.gridGraphList.Add((GridGraph)AstarPath.active.graphs[2]);
				}
				if ((!this.gc.sessionDataBig.fourPlayerMode || this.gc.sessionDataBig.threePlayer) && (!this.gc.multiplayerMode || isClient))
				{
					AstarPath.active.data.RemoveGraph(AstarPath.active.graphs[3]);
					return;
				}
				this.graphMaskList.Add(GraphMask.FromGraph(AstarPath.active.graphs[3]));
				this.gridGraphList.Add((GridGraph)AstarPath.active.graphs[3]);
				return;
			}
			else
			{
				this.updatingGraph = new bool[1];
			}
		}
	}

	private Vector3 PointToGraphSpace(Vector3 p, GridGraph myGraph)
	{
		return myGraph.transform.InverseTransform(p);
	}

	public void UpdateGraph(int graphNum, Vector3 newPos)
	{
		if (this.updatingGraph[graphNum])
		{
			return;
		}
		this.updatingGraph[graphNum] = true;
		IEnumerator ie = this.UpdateGraphCoroutine(graphNum, newPos);
		AstarPath.active.AddWorkItem(new AstarWorkItem(delegate(IWorkItemContext context, bool force)
		{
			if (force)
			{
				while (ie.MoveNext())
				{
				}
			}
			bool flag;
			try
			{
				flag = !ie.MoveNext();
			}
			catch (Exception ex)
			{
				Debug.LogException(ex, this);
				flag = true;
			}
			if (flag)
			{
				this.updatingGraph[graphNum] = false;
			}
			return flag;
		}));
	}

	private IEnumerator UpdateGraphCoroutine(int graphNum, Vector3 newPos)
	{
		GridGraph myGraph = (GridGraph)AstarPath.active.graphs[graphNum];
		Vector3 vector = this.PointToGraphSpace(newPos, myGraph) - this.PointToGraphSpace(myGraph.center, myGraph);
		vector.x = Mathf.Round(vector.x);
		vector.z = Mathf.Round(vector.z);
		vector.y = 0f;
		if (vector == Vector3.zero)
		{
			yield break;
		}
		Int2 offset = new Int2(-Mathf.RoundToInt(vector.x), -Mathf.RoundToInt(vector.z));
		myGraph.center += myGraph.transform.TransformVector(vector);
		myGraph.UpdateTransform();
		int width = myGraph.width;
		int depth = myGraph.depth;
		int layers = myGraph.LayerCount;
		LayerGridGraph layerGridGraph = myGraph as LayerGridGraph;
		GridNodeBase[] nodes;
		if (layerGridGraph != null)
		{
			GridNodeBase[] array = layerGridGraph.nodes;
			nodes = array;
		}
		else
		{
			GridNodeBase[] array = myGraph.nodes;
			nodes = array;
		}
		if (this.buffer == null || this.buffer.Length != width * depth)
		{
			this.buffer = new GridNodeBase[width * depth];
		}
		if (Mathf.Abs(offset.x) <= width && Mathf.Abs(offset.y) <= depth)
		{
			IntRect recalculateRect = new IntRect(0, 0, offset.x, offset.y);
			if (recalculateRect.xmin > recalculateRect.xmax)
			{
				int xmax = recalculateRect.xmax;
				recalculateRect.xmax = width + recalculateRect.xmin;
				recalculateRect.xmin = width + xmax;
			}
			if (recalculateRect.ymin > recalculateRect.ymax)
			{
				int ymax = recalculateRect.ymax;
				recalculateRect.ymax = depth + recalculateRect.ymin;
				recalculateRect.ymin = depth + ymax;
			}
			IntRect connectionRect = recalculateRect.Expand(1);
			connectionRect = IntRect.Intersection(connectionRect, new IntRect(0, 0, width, depth));
			int num7;
			for (int i = 0; i < layers; i = num7 + 1)
			{
				int layerOffset = i * width * depth;
				for (int j = 0; j < depth; j++)
				{
					int num = j * width;
					int num2 = (j + offset.y + depth) % depth * width;
					for (int k = 0; k < width; k++)
					{
						this.buffer[num2 + (k + offset.x + width) % width] = nodes[layerOffset + num + k];
					}
				}
				yield return null;
				for (int l = 0; l < depth; l++)
				{
					int num3 = l * width;
					for (int m = 0; m < width; m++)
					{
						int num4 = num3 + m;
						GridNodeBase gridNodeBase = this.buffer[num4];
						if (gridNodeBase != null)
						{
							gridNodeBase.NodeInGridIndex = num4;
						}
						nodes[layerOffset + num4] = gridNodeBase;
					}
					int num5;
					int num6;
					if (l >= recalculateRect.ymin && l < recalculateRect.ymax)
					{
						num5 = 0;
						num6 = depth;
					}
					else
					{
						num5 = recalculateRect.xmin;
						num6 = recalculateRect.xmax;
					}
					for (int n = num5; n < num6; n++)
					{
						GridNodeBase gridNodeBase2 = this.buffer[num3 + n];
						if (gridNodeBase2 != null)
						{
							gridNodeBase2.ClearConnections(false);
						}
					}
				}
				yield return null;
				num7 = i;
			}
			int yieldEvery = 1000;
			int num8 = Mathf.Max(Mathf.Abs(offset.x), Mathf.Abs(offset.y)) * Mathf.Max(width, depth);
			yieldEvery = Mathf.Max(yieldEvery, num8 / 10);
			int counter = 0;
			for (int i = 0; i < depth; i = num7 + 1)
			{
				int num9;
				int num10;
				if (i >= recalculateRect.ymin && i < recalculateRect.ymax)
				{
					num9 = 0;
					num10 = width;
				}
				else
				{
					num9 = recalculateRect.xmin;
					num10 = recalculateRect.xmax;
				}
				for (int num11 = num9; num11 < num10; num11++)
				{
					myGraph.RecalculateCell(num11, i, false, false);
				}
				counter += num10 - num9;
				if (counter > yieldEvery)
				{
					counter = 0;
					yield return null;
				}
				num7 = i;
			}
			for (int i = 0; i < depth; i = num7 + 1)
			{
				int num12;
				int num13;
				if (i >= connectionRect.ymin && i < connectionRect.ymax)
				{
					num12 = 0;
					num13 = width;
				}
				else
				{
					num12 = connectionRect.xmin;
					num13 = connectionRect.xmax;
				}
				for (int num14 = num12; num14 < num13; num14++)
				{
					myGraph.CalculateConnections(num14, i);
				}
				counter += num13 - num12;
				if (counter > yieldEvery)
				{
					counter = 0;
					yield return null;
				}
				num7 = i;
			}
			yield return null;
			for (int num15 = 0; num15 < depth; num15++)
			{
				for (int num16 = 0; num16 < width; num16++)
				{
					if (num16 == 0 || num15 == 0 || num16 == width - 1 || num15 == depth - 1)
					{
						myGraph.CalculateConnections(num16, num15);
					}
				}
			}
			recalculateRect = default(IntRect);
			connectionRect = default(IntRect);
		}
		else
		{
			int counter = Mathf.Max(depth * width / 20, 1000);
			int yieldEvery = 0;
			int num7;
			for (int i = 0; i < depth; i = num7 + 1)
			{
				for (int num17 = 0; num17 < width; num17++)
				{
					myGraph.RecalculateCell(num17, i, true, true);
				}
				yieldEvery += width;
				if (yieldEvery > counter)
				{
					yieldEvery = 0;
					yield return null;
				}
				num7 = i;
			}
			for (int i = 0; i < depth; i = num7 + 1)
			{
				for (int num18 = 0; num18 < width; num18++)
				{
					myGraph.CalculateConnections(num18, i);
				}
				yieldEvery += width;
				if (yieldEvery > counter)
				{
					yieldEvery = 0;
					yield return null;
				}
				num7 = i;
			}
		}
		List<Agent> activeBrainAgentList = this.gc.activeBrainAgentList;
		for (int num19 = 0; num19 < this.gc.activeBrainAgentList.Count; num19++)
		{
			Agent agent = activeBrainAgentList[num19];
			if (agent.pathing == 1)
			{
				agent.pathfindingAI.rePath = true;
				agent.pathfindingAI.UpdateTargetPosition();
			}
		}
		yield break;
	}
}
