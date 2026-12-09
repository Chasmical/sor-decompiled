using System;
using UnityEngine;

namespace Light2D
{
	[ExecuteInEditMode]
	public class LightObstacleGenerator : MonoBehaviour
	{
		public Color MultiplicativeColor = new Color(0f, 0f, 0f, 1f);

		public Color AdditiveColor;

		public Material Material;

		public float LightObstacleScale = 1f;

		private void Awake()
		{
			if (!Application.isPlaying)
			{
				return;
			}
			GameObject gameObject = new GameObject(base.gameObject.name + " Light Obstacle");
			gameObject.transform.parent = base.gameObject.transform;
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localRotation = Quaternion.identity;
			gameObject.transform.localScale = Vector3.one * this.LightObstacleScale;
			if (LightingSystem.Instance != null)
			{
				gameObject.layer = LightingSystem.Instance.LightObstaclesLayer;
			}
			if (base.GetComponent<SpriteRenderer>() != null || base.GetComponent<CustomSprite>() != null)
			{
				LightObstacleSprite lightObstacleSprite = gameObject.AddComponent<LightObstacleSprite>();
				lightObstacleSprite.Color = this.MultiplicativeColor;
				lightObstacleSprite.AdditiveColor = this.AdditiveColor;
				lightObstacleSprite.Material = this.Material;
				if (!GameController.gameController.streamingWorld || GameController.gameController.loadComplete)
				{
				}
			}
			else
			{
				LightObstacleMesh lightObstacleMesh = gameObject.AddComponent<LightObstacleMesh>();
				lightObstacleMesh.MultiplicativeColor = this.MultiplicativeColor;
				lightObstacleMesh.AdditiveColor = this.AdditiveColor;
				lightObstacleMesh.Material = this.Material;
			}
			global::UnityEngine.Object.Destroy(this);
		}
	}
}
