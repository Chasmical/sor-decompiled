using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Light2D.Examples
{
	public class MapGenerator : MonoBehaviour
	{
		public BlockSetProfile BlockSet;

		public bool RandomSeed;

		public int Seed;

		public GameObject MeshObjectPrefab;

		public GameObject LightObstaclesPrefab;

		public GameObject AmbientLightPrefab;

		public Transform Container;

		private Camera _mainCamera;

		private float _randFirstAddX;

		private float _randFirstAddY;

		private float _randSecondAddX;

		private float _randSecondAddY;

		private const int ChunkSize = 32;

		private Dictionary<Point2, GameObject> _tiles = new Dictionary<Point2, GameObject>();

		private Dictionary<Point2, MapGenerator.CollMapPoint> _collMapPoints = new Dictionary<Point2, MapGenerator.CollMapPoint>();

		private List<Vector3> _vertices = new List<Vector3>();

		private List<Vector2> _uvs = new List<Vector2>();

		private List<int> _triangles = new List<int>();

		private List<Color> _lightAbsorptionColors = new List<Color>();

		private List<Color> _lightEmissionColors = new List<Color>();

		private List<Color> _colors = new List<Color>();

		private void Awake()
		{
			this._mainCamera = Camera.main;
			if (this.RandomSeed)
			{
				Point2 point = Point2.Round(global::UnityEngine.Object.FindObjectOfType<Spacecraft>().MainRigidbody.position);
				do
				{
					this.Seed = global::UnityEngine.Random.Range(-9999999, 9999999);
					this.InitRandom();
					this._collMapPoints.Clear();
				}
				while (!this.IsGoodSpawnPoint(point));
			}
			else
			{
				this.InitRandom();
			}
		}

		private void InitRandom()
		{
			SimpleRNG simpleRNG = new SimpleRNG(this.Seed);
			this._randFirstAddX = (simpleRNG.value - 0.5f) * 1000f;
			this._randFirstAddY = (simpleRNG.value - 0.5f) * 10000f;
			this._randSecondAddX = (simpleRNG.value - 0.5f) * 1000f;
			this._randSecondAddY = (simpleRNG.value - 0.5f) * 1000f;
		}

		private void Start()
		{
			foreach (Transform transform in this.Container.Cast<Transform>().ToArray<Transform>())
			{
				Util.Destroy(transform.gameObject);
			}
			base.StartCoroutine(this.ChunkCreatorCoroutine());
			base.StartCoroutine(this.ChunkDestroyerCoroutine());
		}

		private void Update()
		{
		}

		private IEnumerator ChunkCreatorCoroutine()
		{
			bool firstRun = true;
			for (;;)
			{
				Vector3 camPos = this._mainCamera.transform.position;
				Point2 camChunk = Point2.Round(camPos.x / 32f, camPos.y / 32f);
				int camHalfHeight = Mathf.CeilToInt(this._mainCamera.orthographicSize / 32f) + 2;
				int camHalfWidth = Mathf.CeilToInt(this._mainCamera.orthographicSize * this._mainCamera.aspect / 32f) + 2;
				for (int x = camChunk.x - camHalfWidth; x <= camChunk.x + camHalfWidth; x++)
				{
					for (int y = camChunk.y - camHalfHeight; y <= camChunk.y + camHalfHeight; y++)
					{
						camPos = this._mainCamera.transform.position;
						camChunk = Point2.Round(camPos.x / 32f, camPos.y / 32f);
						if (!this._tiles.ContainsKey(new Point2(x, y)))
						{
							GameObject chunk = this.GenerateChunk(x, y);
							this._tiles[new Point2(x, y)] = chunk;
							if (!firstRun)
							{
								yield return null;
							}
						}
					}
					yield return null;
				}
				firstRun = false;
			}
			yield break;
		}

		private IEnumerator ChunkDestroyerCoroutine()
		{
			List<Point2> removedChunks = new List<Point2>();
			for (;;)
			{
				removedChunks.Clear();
				foreach (KeyValuePair<Point2, GameObject> keyValuePair in this._tiles)
				{
					Vector3 position = this._mainCamera.transform.position;
					Point2 point = Point2.Round(position.x / 32f, position.y / 32f);
					int num = Mathf.CeilToInt(this._mainCamera.orthographicSize / 32f) + 20;
					int num2 = Mathf.CeilToInt(this._mainCamera.orthographicSize * this._mainCamera.aspect / 32f) + 20;
					Point2 key = keyValuePair.Key;
					if (key.x < point.x - num2 || key.x > point.x + num2 || key.y < point.y - num || key.y > point.y + num)
					{
						removedChunks.Add(key);
					}
				}
				yield return null;
				foreach (Point2 pos in removedChunks)
				{
					Vector3 camPos = this._mainCamera.transform.position;
					Point2 camChunk = Point2.Round(camPos.x / 32f, camPos.y / 32f);
					int camHalfHeight = Mathf.CeilToInt(this._mainCamera.orthographicSize / 32f) + 2;
					int camHalfWidth = Mathf.CeilToInt(this._mainCamera.orthographicSize * this._mainCamera.aspect / 32f) + 2;
					GameObject chunk = this._tiles[pos];
					if (pos.x < camChunk.x - camHalfWidth || pos.x > camChunk.x + camHalfWidth || pos.y < camChunk.y - camHalfHeight || pos.y > camChunk.y + camHalfHeight)
					{
						global::UnityEngine.Object.Destroy(chunk);
						this._tiles.Remove(pos);
						yield return null;
					}
				}
				yield return null;
			}
			yield break;
		}

		private GameObject GenerateChunk(int chunkX, int chunkY)
		{
			return this.GenerateBlocksJoined(chunkX * 32, chunkY * 32);
		}

		private GameObject GenerateBlocksJoined(int xOffest, int yOffest)
		{
			SimpleRNG simpleRNG = new SimpleRNG(Util.Hash<int>(this.Seed, xOffest, yOffest));
			this._vertices.Clear();
			this._uvs.Clear();
			this._triangles.Clear();
			this._lightAbsorptionColors.Clear();
			this._lightEmissionColors.Clear();
			GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.MeshObjectPrefab);
			gameObject.name = string.Concat(new object[]
			{
				"Block Mesh { X = ",
				xOffest / 32,
				"; Y = ",
				yOffest / 32,
				" }"
			});
			Transform transform = gameObject.transform;
			transform.position = transform.position.WithXY((float)xOffest, (float)yOffest);
			transform.parent = this.Container;
			MapGenerator.CollMapPoint[,] array = new MapGenerator.CollMapPoint[32, 32];
			for (int i = 0; i < 32; i++)
			{
				for (int j = 0; j < 32; j++)
				{
					array[i, j] = this.GetCollMapPoint(i + xOffest, j + yOffest, null);
				}
			}
			int x;
			for (x = 0; x < 32; x++)
			{
				int y;
				for (y = 0; y < 32; y++)
				{
					BlockSetProfile.BlockInfo blockInfo = array[x, y].BlockInfo;
					if (blockInfo.AditionalObjectPrefab != null && blockInfo.AditionalObjectProbability >= simpleRNG.value)
					{
						GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(blockInfo.AditionalObjectPrefab);
						gameObject2.transform.parent = transform;
						gameObject2.transform.localPosition = blockInfo.AditionalObjectPrefab.transform.position.WithXY((float)x + 0.5f, (float)y + 0.5f);
					}
					if (blockInfo.SpriteInfo.Length == 0)
					{
						Debug.LogError("Sprite Info is broken");
					}
					else
					{
						int num = ((this.SafeIndex<MapGenerator.CollMapPoint>(array, x, y + 1, 32, 32, () => this.GetCollMapPoint(x + xOffest, y + yOffest, null)).BlockType != BlockSetProfile.BlockType.CollidingWall) ? 0 : 1) + ((this.SafeIndex<MapGenerator.CollMapPoint>(array, x + 1, y, 32, 32, () => this.GetCollMapPoint(x + xOffest, y + yOffest, null)).BlockType != BlockSetProfile.BlockType.CollidingWall) ? 0 : 2) + ((this.SafeIndex<MapGenerator.CollMapPoint>(array, x, y - 1, 32, 32, () => this.GetCollMapPoint(x + xOffest, y + yOffest, null)).BlockType != BlockSetProfile.BlockType.CollidingWall) ? 0 : 4) + ((this.SafeIndex<MapGenerator.CollMapPoint>(array, x - 1, y, 32, 32, () => this.GetCollMapPoint(x + xOffest, y + yOffest, null)).BlockType != BlockSetProfile.BlockType.CollidingWall) ? 0 : 8);
						this.CreatePoint(x, y, blockInfo, num, false, simpleRNG, null);
					}
				}
			}
			Mesh mesh = new Mesh();
			mesh.vertices = this._vertices.ToArray();
			mesh.uv = this._uvs.ToArray();
			mesh.triangles = this._triangles.ToArray();
			mesh.RecalculateBounds();
			MeshFilter component = gameObject.GetComponent<MeshFilter>();
			component.mesh = mesh;
			MeshRenderer component2 = gameObject.GetComponent<MeshRenderer>();
			Texture2D texture = this.BlockSet.BlockInfos.First<BlockSetProfile.BlockInfo>((BlockSetProfile.BlockInfo bi) => bi.SpriteInfo.Any<Sprite>((Sprite si) => si != null)).SpriteInfo.First<Sprite>((Sprite ti) => ti != null).texture;
			MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
			materialPropertyBlock.SetTexture("_MainTex", texture);
			component2.SetPropertyBlock(materialPropertyBlock);
			for (int k = 0; k < 32; k++)
			{
				int num2 = 0;
				for (int l = 0; l < 32; l++)
				{
					if (array[k, l].BlockInfo.BlockType != BlockSetProfile.BlockType.CollidingWall)
					{
						if (l - num2 > 0)
						{
							BoxCollider2D boxCollider2D = new GameObject
							{
								layer = gameObject.layer,
								transform = 
								{
									parent = transform,
									localPosition = new Vector3((float)k, 0f)
								},
								name = "Collider x = " + k
							}.AddComponent<BoxCollider2D>();
							boxCollider2D.size = new Vector2(1f, (float)(l - num2));
							boxCollider2D.offset = new Vector2(0.5f, (float)num2 + boxCollider2D.size.y / 2f);
						}
						num2 = l + 1;
					}
				}
				if (32 - num2 > 0)
				{
					BoxCollider2D boxCollider2D2 = new GameObject
					{
						layer = gameObject.layer,
						transform = 
						{
							parent = transform,
							localPosition = new Vector3((float)k, 0f)
						},
						name = "Collider x = " + k
					}.AddComponent<BoxCollider2D>();
					boxCollider2D2.size = new Vector2(1f, (float)(32 - num2));
					boxCollider2D2.offset = new Vector2(0.5f, (float)num2 + boxCollider2D2.size.y / 2f);
				}
			}
			GameObject gameObject3 = global::UnityEngine.Object.Instantiate<GameObject>(this.LightObstaclesPrefab);
			gameObject3.transform.parent = transform;
			gameObject3.transform.localPosition = Vector3.zero;
			MeshFilter component3 = gameObject3.GetComponent<MeshFilter>();
			component3.mesh = this.ChunkMeshFromColors(this._lightAbsorptionColors);
			GameObject gameObject4 = global::UnityEngine.Object.Instantiate<GameObject>(this.AmbientLightPrefab);
			gameObject4.transform.parent = transform;
			gameObject4.transform.localPosition = Vector3.zero;
			MeshFilter component4 = gameObject4.GetComponent<MeshFilter>();
			component4.mesh = this.ChunkMeshFromColors(this._lightEmissionColors);
			return gameObject;
		}

		private Mesh ChunkMeshFromColors(List<Color> colors)
		{
			this._vertices.Clear();
			this._triangles.Clear();
			this._colors.Clear();
			for (int i = 0; i < 32; i++)
			{
				int num = 0;
				Color color = colors[i * 32];
				for (int j = 0; j < 32; j++)
				{
					Color color2 = colors[j + i * 32];
					if (color2.r != color.r || color2.g != color.g || color2.b != color.b || color2.a != color.a)
					{
						int count = this._vertices.Count;
						this._vertices.Add(new Vector3((float)i, (float)num, 0f));
						this._vertices.Add(new Vector3((float)(i + 1), (float)num, 0f));
						this._vertices.Add(new Vector3((float)i, (float)j, 0f));
						this._vertices.Add(new Vector3((float)(i + 1), (float)j, 0f));
						this._triangles.Add(count + 2);
						this._triangles.Add(count + 1);
						this._triangles.Add(count);
						this._triangles.Add(count + 1);
						this._triangles.Add(count + 2);
						this._triangles.Add(count + 3);
						for (int k = 0; k < 4; k++)
						{
							this._colors.Add(color);
						}
						color = color2;
						num = j;
					}
				}
				if (32 - num > 0)
				{
					int count2 = this._vertices.Count;
					this._vertices.Add(new Vector3((float)i, (float)num, 0f));
					this._vertices.Add(new Vector3((float)(i + 1), (float)num, 0f));
					this._vertices.Add(new Vector3((float)i, 32f, 0f));
					this._vertices.Add(new Vector3((float)(i + 1), 32f, 0f));
					this._triangles.Add(count2 + 2);
					this._triangles.Add(count2 + 1);
					this._triangles.Add(count2);
					this._triangles.Add(count2 + 1);
					this._triangles.Add(count2 + 2);
					this._triangles.Add(count2 + 3);
					for (int l = 0; l < 4; l++)
					{
						this._colors.Add(color);
					}
				}
			}
			return new Mesh
			{
				vertices = this._vertices.ToArray(),
				triangles = this._triangles.ToArray(),
				colors = this._colors.ToArray()
			};
		}

		private void CreatePoint(int x, int y, BlockSetProfile.BlockInfo blockInfo, int compactInfo, bool noLightEffects, SimpleRNG rand, BlockSetProfile.BlockType? isColliding = null)
		{
			Sprite sprite = blockInfo.SpriteInfo.RandomElement<Sprite>((Sprite ti) => 1, rand);
			if (sprite == null)
			{
				Debug.LogError("Tiling info is broken");
				return;
			}
			this.CreatePoint(x, y, sprite, blockInfo, (isColliding != null) ? isColliding.Value : blockInfo.BlockType, noLightEffects);
		}

		private void CreatePoint(int x, int y, Sprite sprite, BlockSetProfile.BlockInfo blockInfo, BlockSetProfile.BlockType isColliding, bool noLightEffect)
		{
			Vector2 vector = new Vector2((float)sprite.texture.width, (float)sprite.texture.height);
			Rect textureRect = sprite.textureRect;
			int count = this._vertices.Count;
			float num = (float)((isColliding != BlockSetProfile.BlockType.CollidingWall) ? 5 : 0);
			this._vertices.Add(new Vector3((float)x - 0.01f, (float)y - 0.01f, num));
			this._vertices.Add(new Vector3((float)(x + 1) + 0.01f, (float)y - 0.01f, num));
			this._vertices.Add(new Vector3((float)x - 0.01f, (float)(y + 1) + 0.01f, num));
			this._vertices.Add(new Vector3((float)(x + 1) + 0.01f, (float)(y + 1) + 0.01f, num));
			this._uvs.Add(new Vector2(textureRect.xMin / vector.x, textureRect.yMin / vector.y));
			this._uvs.Add(new Vector2(textureRect.xMax / vector.x, textureRect.yMin / vector.y));
			this._uvs.Add(new Vector2(textureRect.xMin / vector.x, textureRect.yMax / vector.y));
			this._uvs.Add(new Vector2(textureRect.xMax / vector.x, textureRect.yMax / vector.y));
			this._triangles.Add(count + 2);
			this._triangles.Add(count + 1);
			this._triangles.Add(count);
			this._triangles.Add(count + 1);
			this._triangles.Add(count + 2);
			this._triangles.Add(count + 3);
			this._lightAbsorptionColors.Add((!noLightEffect) ? blockInfo.LightAbsorption : default(Color));
			this._lightEmissionColors.Add((!noLightEffect) ? blockInfo.LightEmission : default(Color));
		}

		private MapGenerator.CollMapPoint GetCollMapPoint(int x, int y, BlockSetProfile.BlockType? colliding = null)
		{
			MapGenerator.CollMapPoint collMapPoint;
			if (this._collMapPoints.TryGetValue(new Point2(x, y), out collMapPoint) && (colliding == null || colliding.Value == collMapPoint.BlockType))
			{
				return collMapPoint;
			}
			float noise = this.GetNoise(x, y);
			List<BlockSetProfile.BlockInfo> list = this.BlockSet.BlockInfos.FindAll((BlockSetProfile.BlockInfo b) => b.MinNoise <= noise && b.MaxNoise >= noise && (colliding == null || colliding.Value == b.BlockType));
			if (list.Count == 0 && colliding != null)
			{
				list = this.BlockSet.BlockInfos.FindAll((BlockSetProfile.BlockInfo b) => colliding.Value == b.BlockType);
			}
			if (list.Count == 0)
			{
				Debug.LogError("No matching blocks found");
				return default(MapGenerator.CollMapPoint);
			}
			SimpleRNG simpleRNG = new SimpleRNG(Util.Hash<int>(this.Seed, x, y));
			BlockSetProfile.BlockInfo blockInfo = list.RandomElement<BlockSetProfile.BlockInfo>((BlockSetProfile.BlockInfo bi) => bi.Weight, simpleRNG);
			MapGenerator.CollMapPoint collMapPoint2 = new MapGenerator.CollMapPoint(noise)
			{
				BlockInfo = blockInfo,
				BlockType = blockInfo.BlockType
			};
			this._collMapPoints[new Point2(x, y)] = collMapPoint2;
			return collMapPoint2;
		}

		private float GetNoise(int x, int y)
		{
			float num = (Noise.Generate((float)x * this.BlockSet.FirstNoiseScale + this._randFirstAddX, (float)y * this.BlockSet.FirstNoiseScale + this._randFirstAddY) - 0.5f) * 2f;
			float num2 = (Noise.Generate((float)x * this.BlockSet.SecondNoiseScale + this._randSecondAddX, (float)y * this.BlockSet.SecondNoiseScale + this._randSecondAddY) - 0.5f) * 2f;
			return Mathf.Clamp01((num + num2 * this.BlockSet.SecondNoiseMul) / 2f + 0.5f);
		}

		private bool IsGoodSpawnPoint(Point2 point)
		{
			for (int i = point.x - 10; i <= point.x + 10; i++)
			{
				for (int j = point.y - 10; j < point.y + 10; j++)
				{
					if (this.GetCollMapPoint(i, j, null).BlockType == BlockSetProfile.BlockType.CollidingWall)
					{
						return false;
					}
				}
			}
			return true;
		}

		[ContextMenu("Recreate map")]
		private void RecreateMap()
		{
			foreach (KeyValuePair<Point2, GameObject> keyValuePair in this._tiles)
			{
				global::UnityEngine.Object.Destroy(keyValuePair.Value);
			}
			this._tiles.Clear();
		}

		private T SafeIndex<T>(T[,] arr, int x, int y, int w, int h, Func<T> noneFunc)
		{
			if (x < 0 || y < 0 || x >= w || y >= h)
			{
				return noneFunc();
			}
			return arr[x, y];
		}

		private struct CollMapPoint
		{
			public float Noise;

			public BlockSetProfile.BlockInfo BlockInfo;

			public BlockSetProfile.BlockType BlockType;

			public CollMapPoint(float noise)
			{
				this.Noise = noise;
				this.BlockInfo = null;
				this.BlockType = BlockSetProfile.BlockType.Empty;
			}
		}
	}
}
