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

	public Transform tr;

	public Vector2 streamingPos;

	private Vector2 previousStreamingPos;

	private Vector2 previousStreamingPosBig;

	private int previousPlayerWorldPosX;

	private int previousPlayerWorldPosY;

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
		this.tr = base.transform;
		this.originalPosition = this.tr.localPosition;
		if (this.gc.streamingWorld)
		{
			this.tr.localPosition = new Vector2(this.tr.localPosition.x - 120f, this.tr.localPosition.y - 120f);
		}
		this.SetupPlayerMarkers();
		this.streamingPos = new Vector2((float)this.gc.streamingWorldController.GetWorldChunkPos(4), (float)this.gc.streamingWorldController.GetWorldChunkPos(4));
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

	public void SetPlayerMarkersActiveSinglePlayer()
	{
		this.playerMarker.gameObject.SetActive(true);
		if (this.gc.coopMode || this.gc.fourPlayerMode)
		{
			this.playerMarker2.gameObject.SetActive(true);
		}
		if (this.gc.fourPlayerMode)
		{
			this.playerMarker3.gameObject.SetActive(true);
			this.playerMarker4.gameObject.SetActive(true);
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
			for (int i = 0; i < 160; i++)
			{
				for (int j = 0; j < 160; j++)
				{
					this.texture.SetPixel(i, j, this.grayColor);
				}
			}
			int num = (int)this.gc.streamingWorldController.playerCurWorldPos.x;
			int num2 = (int)this.gc.streamingWorldController.playerCurWorldPos.y;
			float num3 = (float)Mathf.Abs(num - this.previousPlayerWorldPosX);
			float num4 = (float)Mathf.Abs(num2 - this.previousPlayerWorldPosY);
			float num5 = 1.5f;
			float num6 = 5f;
			float num7 = 16f * num5;
			float num8 = 16f * num6;
			if (num > this.previousPlayerWorldPosX)
			{
				this.tr.localPosition = new Vector2(this.tr.localPosition.x + num7 * num3, this.tr.localPosition.y);
				this.gc.minimapBig.tr.localPosition = new Vector2(this.gc.minimapBig.tr.localPosition.x + num8 * num3, this.gc.minimapBig.tr.localPosition.y);
				this.streamingPos = new Vector2(this.streamingPos.x - num3, this.streamingPos.y);
			}
			else if (num < this.previousPlayerWorldPosX)
			{
				this.tr.localPosition = new Vector2(this.tr.localPosition.x - num7 * num3, this.tr.localPosition.y);
				this.gc.minimapBig.tr.localPosition = new Vector2(this.gc.minimapBig.tr.localPosition.x - num8 * num3, this.gc.minimapBig.tr.localPosition.y);
				this.streamingPos = new Vector2(this.streamingPos.x + num3, this.streamingPos.y);
			}
			if (num2 > this.previousPlayerWorldPosY)
			{
				this.tr.localPosition = new Vector2(this.tr.localPosition.x, this.tr.localPosition.y + num7 * num4);
				this.gc.minimapBig.tr.localPosition = new Vector2(this.gc.minimapBig.tr.localPosition.x, this.gc.minimapBig.tr.localPosition.y + num8 * num4);
				this.streamingPos = new Vector2(this.streamingPos.x, this.streamingPos.y - num4);
			}
			else if (num2 < this.previousPlayerWorldPosY)
			{
				this.tr.localPosition = new Vector2(this.tr.localPosition.x, this.tr.localPosition.y - num7 * num4);
				this.gc.minimapBig.tr.localPosition = new Vector2(this.gc.minimapBig.tr.localPosition.x, this.gc.minimapBig.tr.localPosition.y - num8 * num4);
				this.streamingPos = new Vector2(this.streamingPos.x, this.streamingPos.y + num4);
			}
			this.previousPlayerWorldPosX = num;
			this.previousPlayerWorldPosY = num2;
			for (int k = 0; k < this.gc.streamingWorldController.tilemaps.Count; k++)
			{
				StreamingTilemaps streamingTilemaps = this.gc.streamingWorldController.tilemaps[k];
				tk2dTileMap tilemapWalls = streamingTilemaps.tilemapWalls;
				TileData[,] tileArray = streamingTilemaps.streamingTileArray.tileArray;
				int num9 = (int)streamingTilemaps.worldChunkPos.x;
				int num10 = (int)streamingTilemaps.worldChunkPos.y;
				for (int l = 0; l < 16; l++)
				{
					for (int m = 0; m < 16; m++)
					{
						int num11 = l + (4 + num9 - num) * 16;
						int num12 = m + (4 + num10 - num2) * 16;
						if (tilemapWalls.GetTile(l, m, 0) != -1)
						{
							this.texture.SetPixel(num11, num12, this.blackColor);
						}
						else
						{
							TileData tileData = tileArray[l, m];
							wallMaterialType wallMaterial = tileData.wallMaterial;
							if (wallMaterial == wallMaterialType.Bars || wallMaterial == wallMaterialType.BarbedWire || wallMaterial == wallMaterialType.LockdownWall)
							{
								this.texture.SetPixel(num11, num12, this.waterColor);
							}
							else if (wallMaterial == wallMaterialType.Window)
							{
								this.texture.SetPixel(num11, num12, this.windowColor);
							}
							else if (tileData.water || tileData.ice || tileData.spillOoze)
							{
								this.texture.SetPixel(num11, num12, this.waterColor);
							}
							else
							{
								this.texture.SetPixel(num11, num12, this.grayColor);
							}
						}
					}
				}
			}
		}
		else
		{
			for (int n = 0; n < 160; n++)
			{
				for (int num13 = 0; num13 < 160; num13++)
				{
					if (this.tileInfo.tilemapWalls.GetTile(n, num13, 0) != -1)
					{
						this.texture.SetPixel(n, num13, this.blackColor);
					}
					else
					{
						TileData tileData2 = this.tileInfo.tileArray[n, num13];
						wallMaterialType wallMaterial2 = tileData2.wallMaterial;
						if (wallMaterial2 == wallMaterialType.Bars || wallMaterial2 == wallMaterialType.BarbedWire || wallMaterial2 == wallMaterialType.LockdownWall)
						{
							this.texture.SetPixel(n, num13, this.waterColor);
						}
						else if (wallMaterial2 == wallMaterialType.Window)
						{
							this.texture.SetPixel(n, num13, this.windowColor);
						}
						else if (tileData2.water || tileData2.ice || tileData2.spillOoze)
						{
							this.texture.SetPixel(n, num13, this.waterColor);
						}
						else
						{
							this.texture.SetPixel(n, num13, this.grayColor);
						}
					}
				}
			}
		}
		this.texture.Apply();
		Sprite sprite = Sprite.Create(this.texture, new Rect(0f, 0f, 160f, 160f), new Vector2(0f, 0f), 0.1f);
		this.image.sprite = sprite;
		this.minimapBig.image.sprite = sprite;
		for (int num14 = 0; num14 < 10; num14++)
		{
			for (int num15 = 0; num15 < 10; num15++)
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
					if (this.loadLevel.mapChunkArray[num14, num15].special == "LevelStart")
					{
						this.startingChunk.rectTransform.anchoredPosition = new Vector2((float)(num14 * 24 + 12), (float)(240 - num15 * 24 - 12));
						this.minimapBig.startingChunk.rectTransform.anchoredPosition = new Vector2((float)(num14 * 80 + 40), (float)(800 - num15 * 80 - 40));
						if (!this.startingChunk.gameObject.activeSelf)
						{
							this.startingChunk.gameObject.SetActive(true);
							this.minimapBig.startingChunk.gameObject.SetActive(true);
						}
					}
					if (this.loadLevel.mapChunkArray[num14, num15].special == "LevelEnd")
					{
						this.endingChunk.rectTransform.anchoredPosition = new Vector2((float)(num14 * 24 + 12), (float)(240 - num15 * 24 - 12));
						this.minimapBig.endingChunk.rectTransform.anchoredPosition = new Vector2((float)(num14 * 80 + 40), (float)(800 - num15 * 80 - 40));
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
		if (!this.gc.streamingWorld)
		{
			this.texture.SetPixel(x, y, this.grayColor);
		}
	}

	public void UpdateMiniMapTileOozeLight(int x, int y)
	{
		if (!this.gc.streamingWorld)
		{
			this.texture.SetPixel(x, y, this.waterColor);
		}
	}

	public void UpdateMiniMapTile(int x, int y)
	{
		if (!this.gc.streamingWorld)
		{
			this.texture.SetPixel(x, y, this.grayColor);
			this.ApplyMinimapTexture();
			return;
		}
		this.UpdateMiniMap();
	}

	public void ApplyMinimapTexture()
	{
		if (!this.gc.streamingWorld)
		{
			this.texture.Apply();
			Sprite sprite = Sprite.Create(this.texture, new Rect(0f, 0f, 160f, 160f), new Vector2(0f, 0f), 0.1f);
			this.image.sprite = sprite;
			this.minimapBig.image.sprite = sprite;
			return;
		}
		this.UpdateMiniMap();
	}

	public void Update()
	{
		if (!this.gc.gameEventsStarted || !this.canvas.enabled)
		{
			return;
		}
		float num = 1.5f;
		float num2 = 5f;
		if (this.gc.streamingWorld && !this.isMinimapBig)
		{
			this.tr.localPosition = new Vector2(this.tr.localPosition.x - (this.gc.playerAgent.tr.position.x / 0.64f * num - this.previousStreamingPos.x), this.tr.localPosition.y - (this.gc.playerAgent.tr.position.y / 0.64f * num - this.previousStreamingPos.y));
			this.previousStreamingPos = this.gc.playerAgent.tr.position / 0.64f * num;
			this.gc.minimapBig.tr.localPosition = new Vector2(this.gc.minimapBig.tr.localPosition.x - (this.gc.playerAgent.tr.position.x / 0.64f * 5f - this.previousStreamingPosBig.x), this.gc.minimapBig.tr.localPosition.y - (this.gc.playerAgent.tr.position.y / 0.64f * num2 - this.previousStreamingPosBig.y));
			this.previousStreamingPosBig = this.gc.playerAgent.tr.position / 0.64f * num2;
		}
		if (this.isMinimapBig)
		{
			num = num2;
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
