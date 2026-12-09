using System;
using UnityEngine;

namespace Light2D
{
	[ExecuteInEditMode]
	[RequireComponent(typeof(Camera))]
	public class LightingSystem : MonoBehaviour
	{
		private GameController gc;

		private bool mediumLighting;

		public float LightPixelSize = 0.05f;

		public float LightCameraSizeAdd = 3f;

		public float LightCameraFovAdd = 30f;

		public bool EnableAmbientLight = true;

		public bool BlurLightSources = true;

		public bool BlurAmbientLight = true;

		public bool HDR = true;

		public bool LightObstaclesAntialiasing = true;

		public float LightObstaclesDistance = 10f;

		public Material AmbientLightComputeMaterial;

		public Material LightOverlayMaterial;

		public Material LightSourcesBlurMaterial;

		public Material AmbientLightBlurMaterial;

		public Camera LightCamera;

		public int LightSourcesLayer;

		public int AmbientLightLayer;

		public int LightObstaclesLayer;

		private RenderTexture _ambientEmissionTexture;

		private RenderTexture _ambientTexture;

		private RenderTexture _prevAmbientTexture;

		private RenderTexture _bluredLightTexture;

		private RenderTexture _obstaclesDownsampledTexture;

		private RenderTexture _lightSourcesTexture;

		private RenderTexture _obstaclesTexture;

		private Camera _camera;

		private ObstacleCameraPostPorcessor _obstaclesPostProcessor;

		private Point2 _lightTextureSize;

		private Vector3 _oldPos;

		private Vector3 _currPos;

		private RenderTextureFormat _texFormat;

		private int _aditionalAmbientLightCycles;

		private RenderTexture _screenBlitTempTex;

		private static LightingSystem _instance;

		private tk2dCamera _tk2dCamera;

		private bool setMediumLighting;

		private float LightPixelsPerUnityMeter
		{
			get
			{
				return 1f / this.LightPixelSize;
			}
		}

		public static LightingSystem Instance
		{
			get
			{
				return (!(LightingSystem._instance != null)) ? (LightingSystem._instance = global::UnityEngine.Object.FindObjectOfType<LightingSystem>()) : LightingSystem._instance;
			}
		}

		private void OnEnable()
		{
			LightingSystem._instance = this;
			this._camera = base.GetComponent<Camera>();
		}

		private void Start()
		{
			if (this.LightCamera == null)
			{
				Debug.LogError("Lighting Camera in LightingSystem is null. Please, select Lighting Camera camera for lighting to work.");
				base.enabled = false;
				return;
			}
			if (this.LightOverlayMaterial == null)
			{
				Debug.LogError("LightOverlayMaterial in LightingSystem is null. Please, select LightOverlayMaterial camera for lighting to work.");
				base.enabled = false;
				return;
			}
			this._camera = base.GetComponent<Camera>();
			if (!SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGBHalf))
			{
				this.HDR = false;
			}
			this._texFormat = ((!this.HDR) ? RenderTextureFormat.ARGB32 : RenderTextureFormat.ARGBHalf);
			float lightPixelsPerUnityMeter = this.LightPixelsPerUnityMeter;
			this.InitTK2D();
			if (this._camera.orthographic)
			{
				float num = (this._camera.orthographicSize + this.LightCameraSizeAdd) * 2f;
				float num2 = (this._camera.orthographicSize * this._camera.aspect + this.LightCameraSizeAdd) * 2f;
				this._lightTextureSize = new Point2(Mathf.RoundToInt(num2 * lightPixelsPerUnityMeter), Mathf.RoundToInt(num * lightPixelsPerUnityMeter));
			}
			else
			{
				float num3 = (this._camera.fieldOfView + this.LightCameraFovAdd) * 0.017453292f / 2f;
				float num4 = Mathf.Tan(num3) * this.LightObstaclesDistance * 2f;
				this.LightCamera.orthographicSize = num4 / 2f;
				float num5 = this._camera.fieldOfView * 0.017453292f / 2f;
				float num6 = Mathf.Tan(num5) * this.LightObstaclesDistance * 2f;
				this._camera.orthographicSize = num6 / 2f;
				int num7 = Mathf.RoundToInt(num4 / this.LightPixelSize);
				float num8 = (float)num7 * this._camera.aspect;
				this._lightTextureSize = Point2.Round(new Vector2(num8, (float)num7));
			}
			if (this._lightTextureSize.x % 2 != 0)
			{
				this._lightTextureSize.x = this._lightTextureSize.x + 1;
			}
			if (this._lightTextureSize.y % 2 != 0)
			{
				this._lightTextureSize.y = this._lightTextureSize.y + 1;
			}
			Point2 point = this._lightTextureSize * ((!this.LightObstaclesAntialiasing) ? 1 : 2);
			this._screenBlitTempTex = new RenderTexture(Screen.width, Screen.height, 0, this._texFormat);
			this.LightCamera.orthographicSize = (float)this._lightTextureSize.y / (2f * lightPixelsPerUnityMeter);
			this.LightCamera.fieldOfView = this._camera.fieldOfView + this.LightCameraFovAdd;
			this.LightCamera.orthographic = this._camera.orthographic;
			this._lightSourcesTexture = new RenderTexture(this._lightTextureSize.x, this._lightTextureSize.y, 0, this._texFormat);
			this._obstaclesTexture = new RenderTexture(point.x, point.y, 0, this._texFormat);
			this._ambientTexture = new RenderTexture(this._lightTextureSize.x, this._lightTextureSize.y, 0, this._texFormat);
			if (this.LightObstaclesAntialiasing)
			{
				this._obstaclesDownsampledTexture = new RenderTexture(this._lightTextureSize.x, this._lightTextureSize.y, 0, this._texFormat);
			}
			this.LightCamera.aspect = (float)this._lightTextureSize.x / (float)this._lightTextureSize.y;
			this._obstaclesPostProcessor = new ObstacleCameraPostPorcessor();
		}

		private void OnRenderImage(RenderTexture src, RenderTexture dest)
		{
			this.Update2DTK();
			this.UpdateCamera();
			if (!this.mediumLighting)
			{
				this.RenderObstacles();
			}
			this.SetupShaders();
			this.RenderLightSources();
			this.RenderAmbientLight();
			this.RenderLightOverlay(src, dest);
		}

		private void InitTK2D()
		{
			this._tk2dCamera = base.GetComponent<tk2dCamera>();
			if (this._tk2dCamera != null && this._tk2dCamera.CameraSettings.projection == tk2dCameraSettings.ProjectionType.Orthographic)
			{
				this._camera.orthographic = true;
				this._camera.orthographicSize = this._tk2dCamera.ScreenExtents.yMax;
			}
		}

		private void Update2DTK()
		{
			if (this._tk2dCamera != null && this._tk2dCamera.CameraSettings.projection == tk2dCameraSettings.ProjectionType.Orthographic)
			{
				this._camera.orthographic = true;
				this._camera.orthographicSize = this._tk2dCamera.ScreenExtents.yMax;
			}
		}

		private void LateUpdate()
		{
		}

		private void RenderObstacles()
		{
			if (!this.setMediumLighting)
			{
				this.gc = GameController.gameController;
				if (this.gc.lightingType == "Med" || this.gc.consoleVersion)
				{
					this.mediumLighting = true;
				}
				this.setMediumLighting = true;
				if (this.gc.loadComplete)
				{
					return;
				}
			}
			this.LightCamera.enabled = false;
			this.LightCamera.targetTexture = this._obstaclesTexture;
			this.LightCamera.cullingMask = 1 << this.LightObstaclesLayer;
			this.LightCamera.backgroundColor = new Color(1f, 1f, 1f, 0f);
			this._obstaclesPostProcessor.DrawMesh(this.LightCamera, (float)((!this.LightObstaclesAntialiasing) ? 1 : 2));
			this.LightCamera.Render();
			this.LightCamera.targetTexture = null;
			this.LightCamera.cullingMask = 0;
			this.LightCamera.backgroundColor = new Color(0f, 0f, 0f, 0f);
			if (this.LightObstaclesAntialiasing && this._obstaclesDownsampledTexture != null)
			{
				this._obstaclesDownsampledTexture.DiscardContents();
				Graphics.Blit(this._obstaclesTexture, this._obstaclesDownsampledTexture);
			}
		}

		private void SetupShaders()
		{
			float lightPixelsPerUnityMeter = this.LightPixelsPerUnityMeter;
			if (this.HDR)
			{
				Shader.EnableKeyword("HDR");
			}
			else
			{
				Shader.DisableKeyword("HDR");
			}
			if (this._camera.orthographic)
			{
				Shader.DisableKeyword("PERSPECTIVE_CAMERA");
			}
			else
			{
				Shader.EnableKeyword("PERSPECTIVE_CAMERA");
			}
			Shader.SetGlobalTexture("_ObstacleTex", (!(this._obstaclesDownsampledTexture != null)) ? this._obstaclesTexture : this._obstaclesDownsampledTexture);
			Shader.SetGlobalFloat("_PixelsPerBlock", lightPixelsPerUnityMeter);
		}

		private void RenderLightSources()
		{
			this.LightCamera.targetTexture = this._lightSourcesTexture;
			this.LightCamera.cullingMask = 1 << this.LightSourcesLayer;
			this.LightCamera.backgroundColor = new Color(0f, 0f, 0f, 0f);
			this.LightCamera.Render();
			this.LightCamera.targetTexture = null;
			this.LightCamera.cullingMask = 0;
			if (this.BlurLightSources && this.LightSourcesBlurMaterial != null)
			{
				if (this._bluredLightTexture == null)
				{
					this._bluredLightTexture = new RenderTexture(this._lightTextureSize.x, this._lightTextureSize.y, 0, this._texFormat);
				}
				this._bluredLightTexture.DiscardContents();
				this.LightSourcesBlurMaterial.mainTexture = this._lightSourcesTexture;
				Graphics.Blit(null, this._bluredLightTexture, this.LightSourcesBlurMaterial);
			}
		}

		private void RenderAmbientLight()
		{
			if (this.EnableAmbientLight && this.AmbientLightComputeMaterial != null)
			{
				if (this._ambientTexture == null)
				{
					this._ambientTexture = new RenderTexture(this._lightTextureSize.x, this._lightTextureSize.y, 0, this._texFormat);
				}
				if (this._prevAmbientTexture == null)
				{
					this._prevAmbientTexture = new RenderTexture(this._lightTextureSize.x, this._lightTextureSize.y, 0, this._texFormat);
				}
				if (this._ambientEmissionTexture == null)
				{
					this._ambientEmissionTexture = new RenderTexture(this._lightTextureSize.x, this._lightTextureSize.y, 0, this._texFormat);
				}
				if (this.EnableAmbientLight)
				{
					this.LightCamera.targetTexture = this._ambientEmissionTexture;
					this.LightCamera.cullingMask = 1 << this.AmbientLightLayer;
					this.LightCamera.backgroundColor = new Color(0f, 0f, 0f, 0f);
					this.LightCamera.Render();
					this.LightCamera.targetTexture = null;
					this.LightCamera.cullingMask = 0;
				}
				for (int i = 0; i < this._aditionalAmbientLightCycles + 1; i++)
				{
					RenderTexture prevAmbientTexture = this._prevAmbientTexture;
					this._prevAmbientTexture = this._ambientTexture;
					this._ambientTexture = prevAmbientTexture;
					Vector2 vector = new Vector2((float)this._ambientTexture.width, (float)this._ambientTexture.height);
					Vector2 vector2 = ((this._currPos - this._oldPos) / this.LightPixelSize).Div(vector);
					this._oldPos = this._currPos;
					this.AmbientLightComputeMaterial.SetTexture("_LightSourcesTex", this._ambientEmissionTexture);
					this.AmbientLightComputeMaterial.SetTexture("_MainTex", this._prevAmbientTexture);
					this.AmbientLightComputeMaterial.SetVector("_Shift", vector2);
					this._ambientTexture.DiscardContents();
					Graphics.Blit(null, this._ambientTexture, this.AmbientLightComputeMaterial);
					if (this.BlurAmbientLight && this.AmbientLightBlurMaterial != null)
					{
						this._prevAmbientTexture.DiscardContents();
						this.AmbientLightBlurMaterial.mainTexture = this._ambientTexture;
						Graphics.Blit(null, this._prevAmbientTexture, this.AmbientLightBlurMaterial);
						RenderTexture prevAmbientTexture2 = this._prevAmbientTexture;
						this._prevAmbientTexture = this._ambientTexture;
						this._ambientTexture = prevAmbientTexture2;
					}
				}
				this._aditionalAmbientLightCycles = 0;
			}
		}

		private void RenderLightOverlay(RenderTexture src, RenderTexture dest)
		{
			Vector2 vector = new Vector2(1f / (float)this._lightTextureSize.x, 1f / (float)this._lightTextureSize.y);
			float lightPixelsPerUnityMeter = this.LightPixelsPerUnityMeter;
			Vector2 vector2 = this.LightCamera.transform.position - this._camera.transform.position;
			Vector2 vector3 = Vector2.Scale(vector, -vector2 * lightPixelsPerUnityMeter);
			RenderTexture renderTexture = ((!this.BlurLightSources || !(this.LightSourcesBlurMaterial != null)) ? this._lightSourcesTexture : this._bluredLightTexture);
			float num = this._camera.aspect / this.LightCamera.aspect;
			if (!this._camera.orthographic)
			{
				float num2 = this._camera.fieldOfView * 0.017453292f / 2f;
				float num3 = Mathf.Tan(num2) * this.LightObstaclesDistance * 2f;
				this._camera.orthographicSize = num3 / 2f;
			}
			float num4 = this._camera.orthographicSize / this.LightCamera.orthographicSize;
			Vector2 vector4 = new Vector2(num4 * num, num4);
			this.LightOverlayMaterial.SetTexture("_AmbientLightTex", (!this.EnableAmbientLight) ? null : this._ambientTexture);
			this.LightOverlayMaterial.SetTexture("_LightSourcesTex", renderTexture);
			this.LightOverlayMaterial.SetTexture("_GameTex", src);
			this.LightOverlayMaterial.SetVector("_Offest", vector3);
			this.LightOverlayMaterial.SetVector("_Scale", vector4);
			if (this._screenBlitTempTex == null || this._screenBlitTempTex.width != src.width || this._screenBlitTempTex.height != src.height)
			{
				if (this._screenBlitTempTex != null)
				{
					this._screenBlitTempTex.Release();
				}
				this._screenBlitTempTex = new RenderTexture(src.width, src.height, 0, this._texFormat);
			}
			this._screenBlitTempTex.DiscardContents();
			Graphics.Blit(null, this._screenBlitTempTex, this.LightOverlayMaterial);
			Graphics.Blit(this._screenBlitTempTex, dest);
		}

		private void UpdateCamera()
		{
			float lightPixelsPerUnityMeter = this.LightPixelsPerUnityMeter;
			Vector3 position = this._camera.transform.position;
			Vector3 vector = new Vector3(Mathf.Round(position.x * lightPixelsPerUnityMeter) / lightPixelsPerUnityMeter, Mathf.Round(position.y * lightPixelsPerUnityMeter) / lightPixelsPerUnityMeter, position.z);
			this.LightCamera.transform.position = vector;
			this._currPos = vector;
		}

		public void LoopAmbientLight(int cycles)
		{
			this._aditionalAmbientLightCycles += cycles;
		}
	}
}
