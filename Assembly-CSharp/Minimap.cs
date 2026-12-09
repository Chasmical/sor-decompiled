using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Minimap : MonoBehaviour
{
	private GameController gc;

	public GameResources gr;

	public GameObject go;

	private TileInfo tileInfo;

	public LoadLevel loadLevel;

	public Image image;

	public RectTransform playerMarker;

	public RectTransform playerMarker2;

	public RectTransform playerMarker3;

	public RectTransform playerMarker4;

	public RectTransform playerMarker5;

	public Agent playerMarkerAgent;

	public Agent playerMarker2Agent;

	public Agent playerMarker3Agent;

	public Agent playerMarker4Agent;

	public Agent playerMarker5Agent;

	public Image startingChunk;

	public Image endingChunk;

	private Minimap minimapBig;

	public bool isMinimapBig;

	private Texture2D texture;

	public Color waterColor;

	public Color windowColor;

	public Color blackColor;

	public Color grayColor;

	public Canvas canvas;

	public CanvasGroup canvasGroup;

	public Vector3 originalPosition;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.gr = this.gc.gameResources;
		this.go = base.gameObject;
		if (base.name == "Minimap")
		{
			this.canvas = base.GetComponent<Canvas>();
			this.canvasGroup = base.GetComponent<CanvasGroup>();
		}
		else
		{
			this.canvas = base.transform.parent.GetComponent<Canvas>();
			this.canvasGroup = base.transform.parent.GetComponent<CanvasGroup>();
		}
		this.tileInfo = this.gc.scriptObject.GetComponent<TileInfo>();
		this.loadLevel = this.gc.scriptObject.GetComponent<LoadLevel>();
		this.waterColor = new Color(0.25f, 0.25f, 0.25f, 1f);
		this.windowColor = new Color(0.375f, 0.375f, 0.375f, 1f);
		this.blackColor = Color.black;
		this.grayColor = Color.gray;
		this.originalPosition = base.transform.localPosition;
		this.SetupPlayerMarkers();
	}

	public void SetupPlayerMarkers()
	{
		if (!this.gc.multiplayerMode)
		{
			this.playerMarker = base.transform.Find("PlayerMarker").GetComponent<RectTransform>();
			this.playerMarker2 = base.transform.Find("PlayerMarker2").GetComponent<RectTransform>();
			this.playerMarker3 = base.transform.Find("PlayerMarker3").GetComponent<RectTransform>();
			this.playerMarker4 = base.transform.Find("PlayerMarker4").GetComponent<RectTransform>();
			if (base.name.Contains("Big"))
			{
				this.playerMarker3.transform.Find("Image1").GetComponent<Image>().sprite = this.gr.minimapImages[2];
				this.playerMarker4.transform.Find("Image1").GetComponent<Image>().sprite = this.gr.minimapImages[3];
			}
			else
			{
				this.playerMarker3.GetComponent<Image>().sprite = this.gr.minimapImages[2];
				this.playerMarker4.GetComponent<Image>().sprite = this.gr.minimapImages[3];
			}
			if (!this.gc.coopMode && !this.gc.fourPlayerMode)
			{
				this.playerMarker2 = base.transform.Find("PlayerMarker2").GetComponent<RectTransform>();
				this.playerMarker2.gameObject.SetActive(false);
			}
		}
		if (this.gc.multiplayerMode || (!this.gc.sessionData.gotData && !this.gc.debugMode && !this.gc.sessionDataBig.startedGame))
		{
			this.playerMarker = base.transform.Find("PlayerMarker").GetComponent<RectTransform>();
			this.playerMarker3 = base.transform.Find("PlayerMarker3").GetComponent<RectTransform>();
			this.playerMarker4 = base.transform.Find("PlayerMarker4").GetComponent<RectTransform>();
			this.playerMarker5 = base.transform.Find("PlayerMarker5").GetComponent<RectTransform>();
			this.playerMarker3.gameObject.SetActive(false);
			this.playerMarker4.gameObject.SetActive(false);
			this.playerMarker5.gameObject.SetActive(false);
			this.playerMarker2 = base.transform.Find("PlayerMarker2").GetComponent<RectTransform>();
			this.playerMarker2.gameObject.SetActive(false);
			if (this.gc.multiplayerMode)
			{
				if (base.name.Contains("Big"))
				{
					this.playerMarker3.transform.Find("Image1").GetComponent<Image>().sprite = this.gr.minimapImages[1];
					this.playerMarker4.transform.Find("Image1").GetComponent<Image>().sprite = this.gr.minimapImages[2];
					return;
				}
				this.playerMarker3.GetComponent<Image>().sprite = this.gr.minimapImages[1];
				this.playerMarker4.GetComponent<Image>().sprite = this.gr.minimapImages[2];
				return;
			}
		}
		else
		{
			if (this.gc.fourPlayerMode)
			{
				base.transform.Find("PlayerMarker5").gameObject.SetActive(false);
				return;
			}
			base.transform.Find("PlayerMarker3").gameObject.SetActive(false);
			base.transform.Find("PlayerMarker4").gameObject.SetActive(false);
			base.transform.Find("PlayerMarker5").gameObject.SetActive(false);
		}
	}

	private void Start()
	{
		this.minimapBig = this.gc.minimapBig;
		if (this.minimapBig == this)
		{
			this.isMinimapBig = true;
		}
		if (!this.isMinimapBig)
		{
			this.image = base.transform.Find("MinimapImage").GetComponent<Image>();
		}
		else
		{
			this.image = base.GetComponent<Image>();
		}
		this.texture = new Texture2D(160, 160);
		this.texture.filterMode = FilterMode.Point;
		this.startingChunk = base.transform.Find("StartingChunk").GetComponent<Image>();
		this.endingChunk = base.transform.Find("EndingChunk").GetComponent<Image>();
		this.startingChunk.gameObject.SetActive(false);
		this.endingChunk.gameObject.SetActive(false);
		this.startingChunk.GetComponent<QuestMarkerSmall>().NetworkmarkerName = this.gc.nameDB.GetName(this.startingChunk.name, "Interface");
		this.endingChunk.GetComponent<QuestMarkerSmall>().NetworkmarkerName = this.gc.nameDB.GetName(this.endingChunk.name, "Interface");
		if (this.isMinimapBig)
		{
			float num = 1.5f;
			this.playerMarker.localScale = new Vector3(num, num, 1f);
			this.startingChunk.transform.localScale = new Vector3(num, num, 1f);
			this.endingChunk.transform.localScale = new Vector3(num, num, 1f);
			if (this.gc.coopMode || this.gc.fourPlayerMode)
			{
				this.playerMarker2.localScale = new Vector3(num, num, 1f);
				if (this.gc.fourPlayerMode)
				{
					this.playerMarker3.localScale = new Vector3(num, num, 1f);
					this.playerMarker4.localScale = new Vector3(num, num, 1f);
				}
			}
			if (this.gc.multiplayerMode)
			{
				this.playerMarker3.localScale = new Vector3(num, num, 1f);
				this.playerMarker4.localScale = new Vector3(num, num, 1f);
				this.playerMarker5.localScale = new Vector3(num, num, 1f);
				return;
			}
		}
		else
		{
			this.SetMinimapPosition();
		}
	}

	public void SetMinimapPosition()
	{
		this.go.SetActive(true);
		base.StartCoroutine(this.SetMinimapPosition2());
	}

	public IEnumerator SetMinimapPosition2()
	{
		if (!this.gc.loadComplete)
		{
			while (!this.gc.loadComplete)
			{
				yield return null;
			}
		}
		else
		{
			yield return null;
		}
		if (this.gc.levelType == "Normal")
		{
			if (this.gc.menuGUI.titleScreen)
			{
				base.transform.localPosition = this.originalPosition;
				base.transform.localScale = new Vector3(1f, 1f, 1f);
				if (this.gc.sessionDataBig.minimapSetting == "AlwaysOn")
				{
					this.gc.mainGUI.openedMinimap = true;
					this.go.SetActive(true);
					this.gc.mainGUI.SetInterfaceActive("Minimap", true);
					this.canvasGroup.alpha = 1f;
				}
			}
			else if (this.gc.fourPlayerMode && this.gc.sessionDataBig.threePlayer && this.gc.splitScreenModeFourPlayer == "Split")
			{
				base.transform.localPosition = new Vector3(480f, -270f, this.originalPosition.z);
				base.transform.localScale = new Vector3(2f, 2f, 1f);
				if (this.gc.sessionDataBig.minimapSetting == "AlwaysOn")
				{
					this.gc.mainGUI.openedMinimap = true;
					if (!this.gc.cinematic)
					{
						this.go.SetActive(true);
					}
					this.gc.mainGUI.SetInterfaceActive("Minimap", true);
					this.canvasGroup.alpha = 1f;
				}
			}
			else if (this.gc.fourPlayerMode && this.gc.sessionDataBig.threePlayer && this.gc.splitScreenModeFourPlayer != "Split")
			{
				base.transform.localPosition = new Vector3(this.originalPosition.x, -this.originalPosition.y, this.originalPosition.z);
				base.transform.localScale = new Vector3(1f, 1f, 1f);
				if (this.gc.sessionDataBig.minimapSetting == "AlwaysOn")
				{
					this.gc.mainGUI.openedMinimap = true;
					if (!this.gc.cinematic)
					{
						this.go.SetActive(true);
					}
					this.gc.mainGUI.SetInterfaceActive("Minimap", true);
					this.canvasGroup.alpha = 1f;
				}
			}
			else if (this.gc.fourPlayerMode && this.gc.splitScreenModeFourPlayer == "Split")
			{
				base.transform.localPosition = new Vector3(0f, 0f, this.originalPosition.z);
				base.transform.localScale = new Vector3(1f, 1f, 1f);
				if (this.gc.sessionDataBig.minimapSetting == "AlwaysOn")
				{
					this.gc.mainGUI.openedMinimap = true;
					if (!this.gc.cinematic)
					{
						this.go.SetActive(true);
					}
					this.gc.mainGUI.SetInterfaceActive("Minimap", true);
					this.canvasGroup.alpha = 1f;
				}
			}
			else if (this.gc.coopMode && ((this.gc.splitScreenMode == "Split" && this.gc.ghostPlayer == null) || this.gc.splitScreen))
			{
				base.transform.localPosition = new Vector3(0f, this.originalPosition.y, this.originalPosition.z);
				base.transform.localScale = new Vector3(1f, 1f, 1f);
				if (this.gc.sessionDataBig.minimapSetting == "AlwaysOn")
				{
					this.gc.mainGUI.openedMinimap = true;
					if (!this.gc.cinematic)
					{
						this.go.SetActive(true);
					}
					this.gc.mainGUI.SetInterfaceActive("Minimap", true);
					this.canvasGroup.alpha = 1f;
				}
			}
			else if (this.gc.coopMode || this.gc.fourPlayerMode)
			{
				base.transform.localPosition = new Vector3(0f, this.originalPosition.y, this.originalPosition.z);
				base.transform.localScale = new Vector3(1f, 1f, 1f);
				this.gc.mainGUI.openedMinimap = false;
				this.go.SetActive(false);
				this.gc.mainGUI.SetInterfaceActive("Minimap", false);
			}
		}
		else if (this.gc.levelType != "Tutorial")
		{
			if (!this.gc.coopMode && !this.gc.fourPlayerMode)
			{
				base.transform.localPosition = this.originalPosition;
				base.transform.localScale = new Vector3(1f, 1f, 1f);
				if (this.gc.sessionDataBig.minimapSetting == "AlwaysOn")
				{
					this.gc.mainGUI.openedMinimap = true;
					this.go.SetActive(true);
					this.gc.mainGUI.SetInterfaceActive("Minimap", true);
					this.canvasGroup.alpha = 1f;
				}
			}
			else
			{
				base.transform.localPosition = new Vector3(0f, this.originalPosition.y, this.originalPosition.z);
				base.transform.localScale = new Vector3(1f, 1f, 1f);
				this.gc.mainGUI.openedMinimap = false;
				this.go.SetActive(false);
				this.gc.mainGUI.SetInterfaceActive("Minimap", false);
			}
		}
		if (this.gc.cinematic)
		{
			this.go.SetActive(false);
		}
		yield break;
	}

	public void SetPlayerMarkerInactiveLocal(int playerMarkerNum)
	{
		switch (playerMarkerNum)
		{
		case 1:
			this.playerMarkerAgent = null;
			if (this.playerMarker != null)
			{
				this.playerMarker.gameObject.SetActive(false);
				return;
			}
			break;
		case 2:
			this.playerMarker2Agent = null;
			if (this.playerMarker2 != null)
			{
				this.playerMarker2.gameObject.SetActive(false);
				return;
			}
			break;
		case 3:
			this.playerMarker3Agent = null;
			if (this.playerMarker3 != null)
			{
				this.playerMarker3.gameObject.SetActive(false);
				return;
			}
			break;
		case 4:
			this.playerMarker4Agent = null;
			if (this.playerMarker4 != null)
			{
				this.playerMarker4.gameObject.SetActive(false);
			}
			break;
		default:
			return;
		}
	}

	public void SetPlayerMarkerActive(Agent myAgent, int playerMarkerNum)
	{
		if (myAgent.oma.finishedLevel)
		{
			return;
		}
		switch (playerMarkerNum)
		{
		case 1:
			this.playerMarkerAgent = myAgent;
			this.playerMarker.gameObject.SetActive(true);
			this.playerMarker.GetComponent<QuestMarkerSmall>().NetworkmarkerName = myAgent.playerUniqueID;
			return;
		case 2:
			this.playerMarker3Agent = myAgent;
			this.playerMarker3.gameObject.SetActive(true);
			this.playerMarker3.GetComponent<QuestMarkerSmall>().NetworkmarkerName = myAgent.playerUniqueID;
			return;
		case 3:
			this.playerMarker4Agent = myAgent;
			this.playerMarker4.gameObject.SetActive(true);
			this.playerMarker4.GetComponent<QuestMarkerSmall>().NetworkmarkerName = myAgent.playerUniqueID;
			return;
		case 4:
			this.playerMarker5Agent = myAgent;
			this.playerMarker5.gameObject.SetActive(true);
			this.playerMarker5.GetComponent<QuestMarkerSmall>().NetworkmarkerName = myAgent.playerUniqueID;
			return;
		default:
			return;
		}
	}

	public void SetPlayerMarkerInactive(int playerMarkerNum)
	{
		switch (playerMarkerNum)
		{
		case 1:
			this.playerMarkerAgent = null;
			if (this.playerMarker != null)
			{
				this.playerMarker.gameObject.SetActive(false);
				return;
			}
			break;
		case 2:
			this.playerMarker3Agent = null;
			if (this.playerMarker3 != null)
			{
				this.playerMarker3.gameObject.SetActive(false);
				return;
			}
			break;
		case 3:
			this.playerMarker4Agent = null;
			if (this.playerMarker4 != null)
			{
				this.playerMarker4.gameObject.SetActive(false);
				return;
			}
			break;
		case 4:
			this.playerMarker5Agent = null;
			if (this.playerMarker5 != null)
			{
				this.playerMarker5.gameObject.SetActive(false);
			}
			break;
		default:
			return;
		}
	}

	public void UpdateMiniMap()
	{
		if (this.gc.streamingWorld)
		{
			return;
		}
		for (int i = 0; i < 160; i++)
		{
			for (int j = 0; j < 160; j++)
			{
				if (this.tileInfo.tilemapWalls.GetTile(i, j, 0) != -1)
				{
					this.texture.SetPixel(i, j, this.blackColor);
				}
				else
				{
					TileData tileData = this.tileInfo.tileArray[i, j];
					wallMaterialType wallMaterial = tileData.wallMaterial;
					if (wallMaterial == wallMaterialType.Bars || wallMaterial == wallMaterialType.BarbedWire || wallMaterial == wallMaterialType.LockdownWall)
					{
						this.texture.SetPixel(i, j, this.waterColor);
					}
					else if (wallMaterial == wallMaterialType.Window)
					{
						this.texture.SetPixel(i, j, this.windowColor);
					}
					else if (tileData.water || tileData.ice || tileData.spillOoze)
					{
						this.texture.SetPixel(i, j, this.waterColor);
					}
					else
					{
						this.texture.SetPixel(i, j, this.grayColor);
					}
				}
			}
		}
		this.texture.Apply();
		Sprite sprite = Sprite.Create(this.texture, new Rect(0f, 0f, 160f, 160f), new Vector2(0f, 0f), 0.1f);
		this.image.sprite = sprite;
		this.minimapBig.image.sprite = sprite;
		for (int k = 0; k < 10; k++)
		{
			for (int l = 0; l < 10; l++)
			{
				if (this.gc.levelType == "Tutorial" || this.gc.levelType == "HomeBase")
				{
					if (this.gc.levelType == "HomeBase")
					{
						this.startingChunk.gameObject.SetActive(false);
						this.minimapBig.startingChunk.gameObject.SetActive(false);
					}
					else
					{
						this.startingChunk.gameObject.SetActive(true);
						this.minimapBig.startingChunk.gameObject.SetActive(true);
						this.startingChunk.GetComponent<RectTransform>().anchoredPosition = new Vector2(this.gc.startingPoint.transform.position.x / 0.64f * 1.5f, this.gc.startingPoint.transform.position.y / 0.64f * 1.5f);
						this.minimapBig.startingChunk.GetComponent<RectTransform>().anchoredPosition = new Vector2(this.gc.startingPoint.transform.position.x / 0.64f * 5f, this.gc.startingPoint.transform.position.y / 0.64f * 5f);
					}
					this.endingChunk.gameObject.SetActive(false);
					this.minimapBig.endingChunk.gameObject.SetActive(false);
				}
				else
				{
					if (this.loadLevel.mapChunkArray[k, l].special == "LevelStart")
					{
						this.startingChunk.rectTransform.anchoredPosition = new Vector2((float)(k * 24 + 12), (float)(240 - l * 24 - 12));
						this.minimapBig.startingChunk.rectTransform.anchoredPosition = new Vector2((float)(k * 80 + 40), (float)(800 - l * 80 - 40));
						if (!this.startingChunk.gameObject.activeSelf)
						{
							this.startingChunk.gameObject.SetActive(true);
							this.minimapBig.startingChunk.gameObject.SetActive(true);
						}
					}
					if (this.loadLevel.mapChunkArray[k, l].special == "LevelEnd")
					{
						this.endingChunk.rectTransform.anchoredPosition = new Vector2((float)(k * 24 + 12), (float)(240 - l * 24 - 12));
						this.minimapBig.endingChunk.rectTransform.anchoredPosition = new Vector2((float)(k * 80 + 40), (float)(800 - l * 80 - 40));
						if (!this.endingChunk.gameObject.activeSelf)
						{
							this.endingChunk.gameObject.SetActive(true);
							this.minimapBig.endingChunk.gameObject.SetActive(true);
						}
					}
				}
			}
		}
		if (!this.gc.streamingWorld)
		{
			base.StartCoroutine(this.SetStartingChunkLate());
			base.StartCoroutine(this.SetEndingChunkLate());
		}
		if (this.gc.loadLevel.LevelContainsMayor())
		{
			this.endingChunk.gameObject.SetActive(false);
			this.minimapBig.endingChunk.gameObject.SetActive(false);
		}
	}

	private IEnumerator SetStartingChunkLate()
	{
		int myNum = 0;
		while (this.gc.startingPoint == null)
		{
			int num = myNum;
			myNum = num + 1;
			yield return null;
		}
		float num2 = 1.5f;
		float num3 = 5f;
		this.startingChunk.GetComponent<RectTransform>().anchoredPosition = new Vector2(this.gc.startingPoint.tr.position.x / 0.64f * num2, this.gc.startingPoint.tr.position.y / 0.64f * num2);
		this.minimapBig.startingChunk.GetComponent<RectTransform>().anchoredPosition = new Vector2(this.gc.startingPoint.tr.position.x / 0.64f * num3, this.gc.startingPoint.tr.position.y / 0.64f * num3);
		if (!this.startingChunk.gameObject.activeSelf)
		{
			this.startingChunk.gameObject.SetActive(true);
			this.minimapBig.startingChunk.gameObject.SetActive(true);
		}
		yield break;
	}

	private IEnumerator SetEndingChunkLate()
	{
		int myNum = 0;
		while (this.gc.exitPoint == null)
		{
			int num = myNum;
			myNum = num + 1;
			yield return null;
		}
		float num2 = 1.5f;
		float num3 = 5f;
		this.endingChunk.GetComponent<RectTransform>().anchoredPosition = new Vector2(this.gc.exitPoint.tr.position.x / 0.64f * num2, this.gc.exitPoint.tr.position.y / 0.64f * num2);
		this.minimapBig.endingChunk.GetComponent<RectTransform>().anchoredPosition = new Vector2(this.gc.exitPoint.tr.position.x / 0.64f * num3, this.gc.exitPoint.tr.position.y / 0.64f * num3);
		if (!this.endingChunk.gameObject.activeSelf && this.gc.levelType != "Tutorial")
		{
			this.endingChunk.gameObject.SetActive(true);
			this.minimapBig.endingChunk.gameObject.SetActive(true);
		}
		yield break;
	}

	public void UpdateMiniMapTileLight(int x, int y)
	{
		this.texture.SetPixel(x, y, this.grayColor);
	}

	public void UpdateMiniMapTileOozeLight(int x, int y)
	{
		this.texture.SetPixel(x, y, this.waterColor);
	}

	public void UpdateMiniMapTile(int x, int y)
	{
		this.texture.SetPixel(x, y, this.grayColor);
		this.ApplyMinimapTexture();
	}

	public void ApplyMinimapTexture()
	{
		this.texture.Apply();
		Sprite sprite = Sprite.Create(this.texture, new Rect(0f, 0f, 160f, 160f), new Vector2(0f, 0f), 0.1f);
		this.image.sprite = sprite;
		this.minimapBig.image.sprite = sprite;
	}

	public void Update()
	{
		if (!this.gc.gameEventsStarted || !this.canvas.enabled)
		{
			return;
		}
		float num = 1.5f;
		if (this.isMinimapBig)
		{
			num = 5f;
		}
		if (!this.gc.multiplayerMode && this.gc.playerAgent != null)
		{
			this.playerMarker.anchoredPosition = new Vector2(this.gc.playerAgent.tr.position.x / 0.64f * num, this.gc.playerAgent.tr.position.y / 0.64f * num);
			if (this.gc.coopMode || this.gc.fourPlayerMode)
			{
				this.playerMarker2.anchoredPosition = new Vector2(this.gc.playerAgent2.tr.position.x / 0.64f * num, this.gc.playerAgent2.tr.position.y / 0.64f * num);
				if (this.gc.playerAgent2.finishedLevel || this.gc.playerAgent2.disappearedArcade)
				{
					this.playerMarker2.gameObject.SetActive(false);
				}
				else
				{
					this.playerMarker2.gameObject.SetActive(true);
				}
				if (this.gc.fourPlayerMode)
				{
					this.playerMarker3.anchoredPosition = new Vector2(this.gc.playerAgent3.tr.position.x / 0.64f * num, this.gc.playerAgent3.tr.position.y / 0.64f * num);
					this.playerMarker4.anchoredPosition = new Vector2(this.gc.playerAgent4.tr.position.x / 0.64f * num, this.gc.playerAgent4.tr.position.y / 0.64f * num);
					if (this.gc.playerAgent3.finishedLevel || this.gc.playerAgent3.disappearedArcade)
					{
						this.playerMarker3.gameObject.SetActive(false);
					}
					else
					{
						this.playerMarker3.gameObject.SetActive(true);
					}
					if (this.gc.playerAgent4.finishedLevel || this.gc.playerAgent4.disappearedArcade)
					{
						this.playerMarker4.gameObject.SetActive(false);
					}
					else
					{
						this.playerMarker4.gameObject.SetActive(true);
					}
				}
			}
		}
		if (this.gc.multiplayerMode)
		{
			if (this.playerMarkerAgent != null)
			{
				this.playerMarker.anchoredPosition = new Vector2(this.playerMarkerAgent.tr.position.x / 0.64f * num, this.playerMarkerAgent.tr.position.y / 0.64f * num);
			}
			if (this.playerMarker3Agent != null)
			{
				this.playerMarker3.anchoredPosition = new Vector2(this.playerMarker3Agent.tr.position.x / 0.64f * num, this.playerMarker3Agent.tr.position.y / 0.64f * num);
			}
			if (this.playerMarker4Agent != null)
			{
				this.playerMarker4.anchoredPosition = new Vector2(this.playerMarker4Agent.tr.position.x / 0.64f * num, this.playerMarker4Agent.tr.position.y / 0.64f * num);
			}
			if (this.playerMarker5Agent != null)
			{
				this.playerMarker5.anchoredPosition = new Vector2(this.playerMarker5Agent.tr.position.x / 0.64f * num, this.playerMarker5Agent.tr.position.y / 0.64f * num);
			}
		}
	}
}
