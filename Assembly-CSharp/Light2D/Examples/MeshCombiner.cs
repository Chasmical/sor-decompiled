using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Light2D.Examples
{
	public class MeshCombiner : MonoBehaviour
	{
		private bool _isDone;

		private void OnEnable()
		{
			if (!this._isDone)
			{
				base.StopCoroutine("Combine");
				base.StartCoroutine(this.Combine());
			}
		}

		private IEnumerator Combine()
		{
			yield return null;
			List<IGrouping<MeshCombiner.GroupKey, Renderer>> list = (from r in base.GetComponentsInChildren<Renderer>()
				where r.GetComponent<MeshRenderer>() != null && r.GetComponent<MeshFilter>() != null && r.GetComponent<MeshFilter>().sharedMesh != null
				group r by new MeshCombiner.GroupKey
				{
					Material = r.sharedMaterial,
					SortingOrder = r.sortingOrder,
					Layer = r.gameObject.layer
				}).ToList<IGrouping<MeshCombiner.GroupKey, Renderer>>();
			List<Vector3> list2 = new List<Vector3>(1024);
			List<int> list3 = new List<int>(1024);
			List<Vector2> list4 = new List<Vector2>(1024);
			List<Vector2> list5 = new List<Vector2>(1024);
			List<Color> list6 = new List<Color>(1024);
			foreach (IGrouping<MeshCombiner.GroupKey, Renderer> grouping in list)
			{
				GameObject gameObject = new GameObject("Combined Mesh");
				gameObject.transform.parent = base.transform;
				gameObject.transform.localPosition = Vector3.zero;
				gameObject.transform.localRotation = Quaternion.identity;
				gameObject.transform.localScale = Vector3.one;
				gameObject.layer = grouping.Key.Layer;
				MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
				meshRenderer.material = global::UnityEngine.Object.Instantiate<Material>(grouping.Key.Material);
				meshRenderer.sortingOrder = grouping.Key.SortingOrder;
				Mesh mesh = grouping.First<Renderer>().GetComponent<MeshFilter>().mesh;
				bool flag = mesh.uv != null && mesh.uv.Length != 0;
				bool flag2 = mesh.uv2 != null && mesh.uv2.Length != 0;
				bool flag3 = mesh.colors != null && mesh.colors.Length != 0;
				list2.Clear();
				list3.Clear();
				if (flag)
				{
					list4.Clear();
				}
				if (flag2)
				{
					list5.Clear();
				}
				if (flag3)
				{
					list6.Clear();
				}
				foreach (Renderer renderer in grouping)
				{
					MeshFilter filter = renderer.GetComponent<MeshFilter>();
					Mesh mesh2 = filter.mesh;
					int startVertexIndex = list2.Count;
					list2.AddRange(mesh2.vertices.Select<Vector3, Vector3>((Vector3 v) => filter.transform.TransformPoint(v)));
					list3.AddRange(mesh2.triangles.Select<int, int>((int t) => t + startVertexIndex).ToList<int>());
					if (flag)
					{
						list4.AddRange(mesh2.uv);
					}
					if (flag2)
					{
						list5.AddRange(mesh2.uv2);
					}
					if (flag3)
					{
						list6.AddRange(mesh2.colors);
					}
					global::UnityEngine.Object.Destroy(renderer);
					global::UnityEngine.Object.Destroy(filter);
					CustomSprite component = renderer.GetComponent<CustomSprite>();
					if (component != null)
					{
						global::UnityEngine.Object.Destroy(component);
					}
				}
				Mesh mesh3 = (gameObject.AddComponent<MeshFilter>().mesh = new Mesh());
				mesh3.vertices = list2.ToArray();
				mesh3.triangles = list3.ToArray();
				if (flag)
				{
					mesh3.uv = list4.ToArray();
				}
				if (flag2)
				{
					mesh3.uv2 = list5.ToArray();
				}
				if (flag3)
				{
					mesh3.colors = list6.ToArray();
				}
			}
			this._isDone = true;
			yield break;
		}

		private struct GroupKey : IEquatable<MeshCombiner.GroupKey>
		{
			public Material Material;

			public int SortingOrder;

			public int Layer;

			private static readonly IEqualityComparer<MeshCombiner.GroupKey> MaterialSortingOrderLayerComparerInstance = new MeshCombiner.GroupKey.MaterialSortingOrderLayerEqualityComparer();

			public bool Equals(MeshCombiner.GroupKey other)
			{
				return object.Equals(this.Material, other.Material) && this.SortingOrder == other.SortingOrder && this.Layer == other.Layer;
			}

			public static IEqualityComparer<MeshCombiner.GroupKey> MaterialSortingOrderLayerComparer
			{
				get
				{
					return MeshCombiner.GroupKey.MaterialSortingOrderLayerComparerInstance;
				}
			}

			public override bool Equals(object obj)
			{
				return obj != null && obj is MeshCombiner.GroupKey && this.Equals((MeshCombiner.GroupKey)obj);
			}

			public override int GetHashCode()
			{
				return (((((this.Material != null) ? this.Material.GetHashCode() : 0) * 397) ^ this.SortingOrder) * 397) ^ this.Layer;
			}

			public static bool operator ==(MeshCombiner.GroupKey left, MeshCombiner.GroupKey right)
			{
				return left.Equals(right);
			}

			public static bool operator !=(MeshCombiner.GroupKey left, MeshCombiner.GroupKey right)
			{
				return !left.Equals(right);
			}

			private sealed class MaterialSortingOrderLayerEqualityComparer : IEqualityComparer<MeshCombiner.GroupKey>
			{
				public bool Equals(MeshCombiner.GroupKey x, MeshCombiner.GroupKey y)
				{
					return object.Equals(x.Material, y.Material) && x.SortingOrder == y.SortingOrder && x.Layer == y.Layer;
				}

				public int GetHashCode(MeshCombiner.GroupKey obj)
				{
					return (((((obj.Material != null) ? obj.Material.GetHashCode() : 0) * 397) ^ obj.SortingOrder) * 397) ^ obj.Layer;
				}
			}
		}
	}
}
