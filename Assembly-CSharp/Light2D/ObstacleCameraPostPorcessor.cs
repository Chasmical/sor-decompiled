using System;
using System.Collections.Generic;
using UnityEngine;

namespace Light2D
{
	public class ObstacleCameraPostPorcessor
	{
		private Mesh _mesh;

		private Material _material;

		private Point2 _oldCameraSize;

		private List<Color32> _colors32 = new List<Color32>();

		private List<Vector3> _vertices = new List<Vector3>();

		private List<int> _indices = new List<int>();

		public ObstacleCameraPostPorcessor()
		{
			if (this._material == null)
			{
				this._material = new Material(Shader.Find("Light2D/Obstacle Texture Post Porcessor"));
			}
		}

		public void DrawMesh(Camera camera, float pixelWidth)
		{
			Point2 point = new Point2(Mathf.RoundToInt((float)camera.pixelWidth), Mathf.RoundToInt((float)camera.pixelHeight));
			if (this._oldCameraSize != point || this._mesh == null)
			{
				this._oldCameraSize = point;
				this.CreateMesh(camera, pixelWidth);
			}
			Graphics.DrawMesh(this._mesh, camera.transform.position, camera.transform.rotation, this._material, LightingSystem.Instance.LightObstaclesLayer, camera);
		}

		private void CreateMesh(Camera camera, float pixelWidth)
		{
			Vector2 vector = new Vector2(1f / (float)camera.pixelWidth, 1f / (float)camera.pixelHeight) * pixelWidth;
			this._vertices.Clear();
			this._colors32.Clear();
			this._indices.Clear();
			this.CreateQuad(new Color32(0, 0, 0, 0), vector, Vector2.one - vector);
			this.CreateQuad(Color.white, Vector2.zero, new Vector2(vector.x, 1f));
			this.CreateQuad(Color.white, new Vector2(1f - vector.x, 0f), Vector2.one);
			this.CreateQuad(Color.white, Vector2.zero, new Vector2(1f, vector.y));
			this.CreateQuad(Color.white, new Vector2(0f, 1f - vector.y), Vector2.one);
			if (this._mesh == null)
			{
				this._mesh = new Mesh();
			}
			this._mesh.Clear();
			this._mesh.vertices = this._vertices.ToArray();
			this._mesh.triangles = this._indices.ToArray();
			this._mesh.colors32 = this._colors32.ToArray();
		}

		private void CreateQuad(Color32 color, Vector2 min, Vector2 max)
		{
			min = min * 2f - Vector2.one;
			max = max * 2f - Vector2.one;
			int count = this._vertices.Count;
			this._indices.Add(count);
			this._indices.Add(1 + count);
			this._indices.Add(3 + count);
			this._indices.Add(3 + count);
			this._indices.Add(1 + count);
			this._indices.Add(2 + count);
			this._vertices.Add(new Vector3(min.x, min.y, 1f));
			this._vertices.Add(new Vector3(min.x, max.y, 1f));
			this._vertices.Add(new Vector3(max.x, max.y, 1f));
			this._vertices.Add(new Vector3(max.x, min.y, 1f));
			for (int i = 0; i < 4; i++)
			{
				this._colors32.Add(color);
			}
		}
	}
}
