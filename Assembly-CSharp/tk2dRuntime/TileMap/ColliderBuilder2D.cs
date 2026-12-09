using System;
using System.Collections.Generic;
using UnityEngine;

namespace tk2dRuntime.TileMap
{
	public static class ColliderBuilder2D
	{
		public static void Build(tk2dTileMap tileMap, bool forceBuild)
		{
			bool flag = !forceBuild;
			int num = tileMap.Layers.Length;
			for (int i = 0; i < num; i++)
			{
				Layer layer = tileMap.Layers[i];
				if (!layer.IsEmpty && tileMap.data.Layers[i].generateCollider)
				{
					for (int j = 0; j < layer.numRows; j++)
					{
						int num2 = j * layer.divY;
						for (int k = 0; k < layer.numColumns; k++)
						{
							int num3 = k * layer.divX;
							SpriteChunk chunk = layer.GetChunk(k, j);
							if ((!flag || chunk.Dirty) && !chunk.IsEmpty)
							{
								if (tileMap.data.usePolygonColliders)
								{
									ColliderBuilder2D.BuildPolygonCollidersForChunk(tileMap, chunk, num3, num2);
								}
								else
								{
									ColliderBuilder2D.BuildForChunk(tileMap, chunk, num3, num2);
								}
								PhysicsMaterial2D physicsMaterial2D = tileMap.data.Layers[i].physicsMaterial2D;
								foreach (EdgeCollider2D edgeCollider2D in chunk.edgeColliders)
								{
									if (edgeCollider2D != null)
									{
										edgeCollider2D.sharedMaterial = physicsMaterial2D;
									}
								}
							}
						}
					}
				}
			}
		}

		public static void BuildPolygonCollidersForChunk(tk2dTileMap tileMap, SpriteChunk chunk, int baseX, int baseY)
		{
			EdgeCollider2D[] components = chunk.gameObject.GetComponents<EdgeCollider2D>();
			for (int i = 0; i < components.Length; i++)
			{
				tk2dUtil.DestroyImmediate(components[i]);
			}
			chunk.edgeColliders.Clear();
			PolygonCollider2D[] components2 = chunk.gameObject.GetComponents<PolygonCollider2D>();
			for (int i = 0; i < components2.Length; i++)
			{
				tk2dUtil.DestroyImmediate(components2[i]);
			}
			Vector2[] array = new Vector2[4];
			List<List<Vector2>> list = new List<List<Vector2>>();
			int num = tileMap.SpriteCollectionInst.spriteDefinitions.Length;
			Vector2 vector = new Vector3(tileMap.data.tileSize.x, tileMap.data.tileSize.y);
			GameObject[] tilePrefabs = tileMap.data.tilePrefabs;
			float num2 = 0f;
			float num3 = 0f;
			tileMap.data.GetTileOffset(out num2, out num3);
			List<Vector2> list2 = new List<Vector2>();
			int[] spriteIds = chunk.spriteIds;
			for (int j = 0; j < tileMap.partitionSizeY; j++)
			{
				float num4 = (float)((baseY + j) & 1) * num2;
				for (int k = 0; k < tileMap.partitionSizeX; k++)
				{
					int num5 = spriteIds[j * tileMap.partitionSizeX + k];
					int tileFromRawTile = BuilderUtil.GetTileFromRawTile(num5);
					Vector2 vector2 = new Vector2(vector.x * ((float)k + num4), vector.y * (float)j);
					if (tileFromRawTile >= 0 && tileFromRawTile < num && !tilePrefabs[tileFromRawTile])
					{
						bool flag = BuilderUtil.IsRawTileFlagSet(num5, tk2dTileFlags.FlipX);
						bool flag2 = BuilderUtil.IsRawTileFlagSet(num5, tk2dTileFlags.FlipY);
						bool flag3 = BuilderUtil.IsRawTileFlagSet(num5, tk2dTileFlags.Rot90);
						bool flag4 = false;
						if (flag)
						{
							flag4 = !flag4;
						}
						if (flag2)
						{
							flag4 = !flag4;
						}
						tk2dSpriteDefinition tk2dSpriteDefinition = tileMap.SpriteCollectionInst.spriteDefinitions[tileFromRawTile];
						if (tk2dSpriteDefinition.colliderType == tk2dSpriteDefinition.ColliderType.Box)
						{
							Vector3 vector3 = tk2dSpriteDefinition.colliderVertices[0];
							Vector3 vector4 = tk2dSpriteDefinition.colliderVertices[1];
							Vector3 vector5 = vector3 - vector4;
							Vector3 vector6 = vector3 + vector4;
							array[0] = new Vector2(vector5.x, vector5.y);
							array[1] = new Vector2(vector6.x, vector5.y);
							array[2] = new Vector2(vector6.x, vector6.y);
							array[3] = new Vector2(vector5.x, vector6.y);
							List<Vector2> list3 = new List<Vector2>();
							int num6 = (flag4 ? 3 : 0);
							int num7 = (flag4 ? (-1) : 4);
							int num8 = (flag4 ? (-1) : 1);
							for (int num9 = num6; num9 != num7; num9 += num8)
							{
								list3.Add(BuilderUtil.ApplySpriteVertexTileFlags(tileMap, tk2dSpriteDefinition, array[num9], flag, flag2, flag3) + vector2);
							}
							list.Add(list3);
						}
						else if (tk2dSpriteDefinition.colliderType == tk2dSpriteDefinition.ColliderType.Mesh)
						{
							list2.Clear();
							List<Vector2> list4 = new List<Vector2>();
							foreach (tk2dCollider2DData tk2dCollider2DData in tk2dSpriteDefinition.polygonCollider2D)
							{
								foreach (Vector2 vector7 in tk2dCollider2DData.points)
								{
									list2.Add(BuilderUtil.ApplySpriteVertexTileFlags(tileMap, tk2dSpriteDefinition, vector7, flag, flag2, flag3) + vector2);
								}
								int num10 = tk2dCollider2DData.points.Length;
								if (flag4)
								{
									for (int m = list2.Count - 1; m >= 0; m--)
									{
										list4.Add(list2[m]);
									}
								}
								else
								{
									for (int n = 0; n < num10; n++)
									{
										list4.Add(list2[n]);
									}
								}
							}
							list.Add(list4);
						}
					}
				}
			}
			int num11 = 64;
			int num12 = 0;
			int num14;
			for (int num13 = list.Count; num13 > 0; num13 -= num14)
			{
				num14 = Mathf.Min(num11, num13);
				PolygonCollider2D polygonCollider2D2 = chunk.gameObject.AddComponent<PolygonCollider2D>();
				polygonCollider2D2.pathCount = num14;
				for (int num15 = 0; num15 < num14; num15++)
				{
					polygonCollider2D2.SetPath(num15, list[num12 + num15].ToArray());
				}
				num12 += num14;
			}
		}

		public static void BuildForChunk(tk2dTileMap tileMap, SpriteChunk chunk, int baseX, int baseY)
		{
			Vector2[] array = new Vector2[0];
			int[] array2 = new int[0];
			List<Vector2[]> list = new List<Vector2[]>();
			ColliderBuilder2D.BuildLocalMeshForChunk(tileMap, chunk, baseX, baseY, ref array, ref array2);
			if (array2.Length > 4)
			{
				array = ColliderBuilder2D.WeldVertices(array, ref array2);
				array2 = ColliderBuilder2D.RemoveDuplicateEdges(array2);
			}
			list = ColliderBuilder2D.MergeEdges(array, array2);
			if (chunk.meshCollider != null)
			{
				tk2dUtil.DestroyImmediate(chunk.meshCollider);
				chunk.meshCollider = null;
			}
			PolygonCollider2D[] components = chunk.gameObject.GetComponents<PolygonCollider2D>();
			for (int i = 0; i < components.Length; i++)
			{
				tk2dUtil.DestroyImmediate(components[i]);
			}
			if (list.Count == 0)
			{
				for (int j = 0; j < chunk.edgeColliders.Count; j++)
				{
					if (chunk.edgeColliders[j] != null)
					{
						tk2dUtil.DestroyImmediate(chunk.edgeColliders[j]);
					}
				}
				chunk.edgeColliders.Clear();
				return;
			}
			int count = list.Count;
			for (int k = count; k < chunk.edgeColliders.Count; k++)
			{
				if (chunk.edgeColliders[k] != null)
				{
					tk2dUtil.DestroyImmediate(chunk.edgeColliders[k]);
				}
			}
			int num = chunk.edgeColliders.Count - count;
			if (num > 0)
			{
				chunk.edgeColliders.RemoveRange(chunk.edgeColliders.Count - num, num);
			}
			for (int l = 0; l < chunk.edgeColliders.Count; l++)
			{
				if (chunk.edgeColliders[l] == null)
				{
					chunk.edgeColliders[l] = tk2dUtil.AddComponent<EdgeCollider2D>(chunk.gameObject);
				}
			}
			while (chunk.edgeColliders.Count < count)
			{
				chunk.edgeColliders.Add(tk2dUtil.AddComponent<EdgeCollider2D>(chunk.gameObject));
			}
			for (int m = 0; m < count; m++)
			{
				chunk.edgeColliders[m].points = list[m];
			}
		}

		private static void BuildLocalMeshForChunk(tk2dTileMap tileMap, SpriteChunk chunk, int baseX, int baseY, ref Vector2[] vertices, ref int[] indices)
		{
			List<Vector2> list = new List<Vector2>();
			List<int> list2 = new List<int>();
			Vector2[] array = new Vector2[4];
			int[] array2 = new int[] { 0, 1, 1, 2, 2, 3, 3, 0 };
			int[] array3 = new int[] { 0, 3, 3, 2, 2, 1, 1, 0 };
			int num = tileMap.SpriteCollectionInst.spriteDefinitions.Length;
			Vector2 vector = new Vector3(tileMap.data.tileSize.x, tileMap.data.tileSize.y);
			GameObject[] tilePrefabs = tileMap.data.tilePrefabs;
			float num2 = 0f;
			float num3 = 0f;
			tileMap.data.GetTileOffset(out num2, out num3);
			int[] spriteIds = chunk.spriteIds;
			for (int i = 0; i < tileMap.partitionSizeY; i++)
			{
				float num4 = (float)((baseY + i) & 1) * num2;
				for (int j = 0; j < tileMap.partitionSizeX; j++)
				{
					int num5 = spriteIds[i * tileMap.partitionSizeX + j];
					int tileFromRawTile = BuilderUtil.GetTileFromRawTile(num5);
					Vector2 vector2 = new Vector2(vector.x * ((float)j + num4), vector.y * (float)i);
					if (tileFromRawTile >= 0 && tileFromRawTile < num && !tilePrefabs[tileFromRawTile])
					{
						bool flag = BuilderUtil.IsRawTileFlagSet(num5, tk2dTileFlags.FlipX);
						bool flag2 = BuilderUtil.IsRawTileFlagSet(num5, tk2dTileFlags.FlipY);
						bool flag3 = BuilderUtil.IsRawTileFlagSet(num5, tk2dTileFlags.Rot90);
						bool flag4 = false;
						if (flag)
						{
							flag4 = !flag4;
						}
						if (flag2)
						{
							flag4 = !flag4;
						}
						tk2dSpriteDefinition tk2dSpriteDefinition = tileMap.SpriteCollectionInst.spriteDefinitions[tileFromRawTile];
						int num6 = list.Count;
						if (tk2dSpriteDefinition.colliderType == tk2dSpriteDefinition.ColliderType.Box)
						{
							Vector3 vector3 = tk2dSpriteDefinition.colliderVertices[0];
							Vector3 vector4 = tk2dSpriteDefinition.colliderVertices[1];
							Vector3 vector5 = vector3 - vector4;
							Vector3 vector6 = vector3 + vector4;
							array[0] = new Vector2(vector5.x, vector5.y);
							array[1] = new Vector2(vector6.x, vector5.y);
							array[2] = new Vector2(vector6.x, vector6.y);
							array[3] = new Vector2(vector5.x, vector6.y);
							for (int k = 0; k < 4; k++)
							{
								list.Add(BuilderUtil.ApplySpriteVertexTileFlags(tileMap, tk2dSpriteDefinition, array[k], flag, flag2, flag3) + vector2);
							}
							int[] array4 = (flag4 ? array3 : array2);
							for (int l = 0; l < 8; l++)
							{
								list2.Add(num6 + array4[l]);
							}
						}
						else if (tk2dSpriteDefinition.colliderType == tk2dSpriteDefinition.ColliderType.Mesh)
						{
							foreach (tk2dCollider2DData tk2dCollider2DData in tk2dSpriteDefinition.edgeCollider2D)
							{
								num6 = list.Count;
								foreach (Vector2 vector7 in tk2dCollider2DData.points)
								{
									list.Add(BuilderUtil.ApplySpriteVertexTileFlags(tileMap, tk2dSpriteDefinition, vector7, flag, flag2, flag3) + vector2);
								}
								int num7 = tk2dCollider2DData.points.Length;
								if (flag4)
								{
									for (int num8 = num7 - 1; num8 > 0; num8--)
									{
										list2.Add(num6 + num8);
										list2.Add(num6 + num8 - 1);
									}
								}
								else
								{
									for (int num9 = 0; num9 < num7 - 1; num9++)
									{
										list2.Add(num6 + num9);
										list2.Add(num6 + num9 + 1);
									}
								}
							}
							foreach (tk2dCollider2DData tk2dCollider2DData2 in tk2dSpriteDefinition.polygonCollider2D)
							{
								num6 = list.Count;
								foreach (Vector2 vector8 in tk2dCollider2DData2.points)
								{
									list.Add(BuilderUtil.ApplySpriteVertexTileFlags(tileMap, tk2dSpriteDefinition, vector8, flag, flag2, flag3) + vector2);
								}
								int num10 = tk2dCollider2DData2.points.Length;
								if (flag4)
								{
									for (int num11 = num10; num11 > 0; num11--)
									{
										list2.Add(num6 + num11 % num10);
										list2.Add(num6 + num11 - 1);
									}
								}
								else
								{
									for (int num12 = 0; num12 < num10; num12++)
									{
										list2.Add(num6 + num12);
										list2.Add(num6 + (num12 + 1) % num10);
									}
								}
							}
						}
					}
				}
			}
			vertices = list.ToArray();
			indices = list2.ToArray();
		}

		private static int CompareWeldVertices(Vector2 a, Vector2 b)
		{
			float num = 0.01f;
			float num2 = a.x - b.x;
			if (Mathf.Abs(num2) > num)
			{
				return (int)Mathf.Sign(num2);
			}
			float num3 = a.y - b.y;
			if (Mathf.Abs(num3) > num)
			{
				return (int)Mathf.Sign(num3);
			}
			return 0;
		}

		private static Vector2[] WeldVertices(Vector2[] vertices, ref int[] indices)
		{
			int[] array = new int[vertices.Length];
			for (int i = 0; i < vertices.Length; i++)
			{
				array[i] = i;
			}
			Array.Sort<int>(array, (int a, int b) => ColliderBuilder2D.CompareWeldVertices(vertices[a], vertices[b]));
			List<Vector2> list = new List<Vector2>();
			int[] array2 = new int[vertices.Length];
			Vector2 vector = vertices[array[0]];
			list.Add(vector);
			array2[array[0]] = list.Count - 1;
			for (int j = 1; j < array.Length; j++)
			{
				Vector2 vector2 = vertices[array[j]];
				if (ColliderBuilder2D.CompareWeldVertices(vector2, vector) != 0)
				{
					vector = vector2;
					list.Add(vector);
					array2[array[j]] = list.Count - 1;
				}
				array2[array[j]] = list.Count - 1;
			}
			for (int k = 0; k < indices.Length; k++)
			{
				indices[k] = array2[indices[k]];
			}
			return list.ToArray();
		}

		private static int CompareDuplicateFaces(int[] indices, int face0index, int face1index)
		{
			for (int i = 0; i < 2; i++)
			{
				int num = indices[face0index + i] - indices[face1index + i];
				if (num != 0)
				{
					return num;
				}
			}
			return 0;
		}

		private static int[] RemoveDuplicateEdges(int[] indices)
		{
			int[] sortedFaceIndices = new int[indices.Length];
			for (int i = 0; i < indices.Length; i += 2)
			{
				if (indices[i] > indices[i + 1])
				{
					sortedFaceIndices[i] = indices[i + 1];
					sortedFaceIndices[i + 1] = indices[i];
				}
				else
				{
					sortedFaceIndices[i] = indices[i];
					sortedFaceIndices[i + 1] = indices[i + 1];
				}
			}
			int[] array = new int[indices.Length / 2];
			for (int j = 0; j < indices.Length; j += 2)
			{
				array[j / 2] = j;
			}
			Array.Sort<int>(array, (int a, int b) => ColliderBuilder2D.CompareDuplicateFaces(sortedFaceIndices, a, b));
			List<int> list = new List<int>();
			for (int k = 0; k < array.Length; k++)
			{
				if (k != array.Length - 1 && ColliderBuilder2D.CompareDuplicateFaces(sortedFaceIndices, array[k], array[k + 1]) == 0)
				{
					k++;
				}
				else
				{
					for (int l = 0; l < 2; l++)
					{
						list.Add(indices[array[k] + l]);
					}
				}
			}
			return list.ToArray();
		}

		private static List<Vector2[]> MergeEdges(Vector2[] verts, int[] indices)
		{
			List<Vector2[]> list = new List<Vector2[]>();
			List<Vector2> list2 = new List<Vector2>();
			List<int> list3 = new List<int>();
			Vector2 vector = Vector2.zero;
			Vector2 zero = Vector2.zero;
			bool[] array = new bool[indices.Length / 2];
			bool flag = true;
			while (flag)
			{
				flag = false;
				for (int i = 0; i < array.Length; i++)
				{
					if (!array[i])
					{
						array[i] = true;
						int num = indices[i * 2];
						int num2 = indices[i * 2 + 1];
						vector = (verts[num2] - verts[num]).normalized;
						list3.Add(num);
						list3.Add(num2);
						for (int j = i + 1; j < array.Length; j++)
						{
							if (!array[j])
							{
								int num3 = indices[j * 2];
								if (num3 == num2)
								{
									int num4 = indices[j * 2 + 1];
									Vector2 normalized = (verts[num4] - verts[num3]).normalized;
									if (Vector2.Dot(normalized, vector) > 0.999f)
									{
										list3.RemoveAt(list3.Count - 1);
									}
									list3.Add(num4);
									array[j] = true;
									vector = normalized;
									j = i;
									num2 = num4;
								}
							}
						}
						flag = true;
						break;
					}
				}
				if (flag)
				{
					list2.Clear();
					list2.Capacity = Mathf.Max(list2.Capacity, list3.Count);
					for (int k = 0; k < list3.Count; k++)
					{
						list2.Add(verts[list3[k]]);
					}
					list.Add(list2.ToArray());
					list3.Clear();
				}
			}
			return list;
		}
	}
}
