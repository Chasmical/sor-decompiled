using System;
using UnityEngine;

public class BasicLight : MonoBehaviour
{
	private GameController gc;

	private GameResources gr;

	public RandomSelection rnd;

	public GameObject chunkPrefab;

	public LoadLevel loadLevel;

	public TileInfo tileInfo;

	public tk2dTileMap tilemapWalls;

	private Color32 defaultColor;

	private Color32 labColor;

	private Color32 homeColor;

	private Color32 whiteColor;

	private Color32 redColor;

	private Color32 pinkColor;

	private Color32 pinkWhiteColor;

	private Color32 purpleColor;

	private Color32 blueColor;

	private Color32 cyanColor;

	private Color32 greenColor;

	private Color32 cyanGreenColor;

	private Color32 poolColor;

	private Color32 zooColor;

	private Color32 lightBlueColor;

	private Color32 homeColorUptown;

	private Color32 fireStationColor;

	public void GetInfo()
	{
		this.gc = GameController.gameController;
		this.gr = this.gc.gameResources;
		this.rnd = this.gc.scriptObject.GetComponent<RandomSelection>();
		this.loadLevel = this.gc.scriptObject.GetComponent<LoadLevel>();
		this.tileInfo = this.gc.scriptObject.GetComponent<TileInfo>();
		this.tilemapWalls = this.tileInfo.tilemapWalls;
		this.defaultColor = new Color32(161, 161, 161, 105);
		this.labColor = new Color32(0, 213, byte.MaxValue, 105);
		this.labColor = new Color32(0, 213, byte.MaxValue, 64);
		this.labColor = new Color32(64, 224, byte.MaxValue, 180);
		this.homeColor = new Color32(129, 67, 0, 149);
		this.homeColor = new Color32(227, 163, 23, 149);
		this.homeColor = new Color32(199, 174, 120, 60);
		this.homeColor = new Color32(199, 174, 120, 160);
		this.whiteColor = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, 120);
		this.redColor = new Color32(159, 0, 0, 200);
		this.pinkColor = new Color32(159, 0, 148, 200);
		this.pinkWhiteColor = new Color32(208, 163, byte.MaxValue, 120);
		this.purpleColor = new Color32(111, 0, 159, 200);
		this.blueColor = new Color32(62, 62, byte.MaxValue, 200);
		this.cyanColor = new Color32(0, 113, 159, 200);
		this.greenColor = new Color32(0, 159, 60, 200);
		this.cyanGreenColor = new Color32(0, 180, 143, 200);
		this.poolColor = new Color32(0, 213, byte.MaxValue, 85);
		this.zooColor = new Color32(0, byte.MaxValue, 181, 85);
		this.lightBlueColor = new Color32(124, 151, 189, 180);
		this.homeColorUptown = new Color32(205, 173, 219, 85);
		this.fireStationColor = new Color32(125, 87, 248, 111);
	}

	public void Spawn(SpawnerBasic spawner, string lightRealName, Vector2 myPos, Vector2 myScale)
	{
		if (!this.gc.serverPlayer)
		{
			spawner.spawned = true;
			if (this.gc.loadLevel.startedSetupMore && !this.gc.streamingWorld)
			{
				return;
			}
		}
		if (this.gc.streamingWorld)
		{
			myPos = new Vector2(myPos.x - 0.64f, myPos.y - 0.64f);
		}
		Chunk startingChunkReal = spawner.startingChunkReal;
		Vector3 vector = new Vector3(myPos.x, myPos.y, -0.5f);
		if ((this.gc.lightingType == "Med" && spawner.onlyFull) || (this.gc.lightingType == "Full" && spawner.onlyMed))
		{
			return;
		}
		if (this.gc.lightingType == "Med" && spawner.lightSizeMedX != 0 && spawner.lightSizeMedY != 0)
		{
			string text = "N";
			if (startingChunkReal.chunkDirX == "Reverse" && !spawner.skipRotations && text != null)
			{
				if (!(text == "N"))
				{
					if (!(text == "S"))
					{
						if (!(text == "E"))
						{
							if (text == "W")
							{
								text = "E";
							}
						}
						else
						{
							text = "W";
						}
					}
					else
					{
						text = "S";
					}
				}
				else
				{
					text = "N";
				}
			}
			if (startingChunkReal.chunkDirY == "Reverse" && !spawner.skipRotations && text != null)
			{
				if (!(text == "N"))
				{
					if (!(text == "S"))
					{
						if (!(text == "E"))
						{
							if (text == "W")
							{
								text = "W";
							}
						}
						else
						{
							text = "E";
						}
					}
					else
					{
						text = "N";
					}
				}
				else
				{
					text = "S";
				}
			}
			if (startingChunkReal.chunkRotate == 1 && !spawner.skipRotations && text != null)
			{
				if (!(text == "N"))
				{
					if (!(text == "S"))
					{
						if (!(text == "E"))
						{
							if (text == "W")
							{
								text = "S";
							}
						}
						else
						{
							text = "N";
						}
					}
					else
					{
						text = "E";
					}
				}
				else
				{
					text = "W";
				}
			}
			if (text == "E" || text == "W")
			{
				int lightSizeMedX = spawner.lightSizeMedX;
				spawner.lightSizeMedX = spawner.lightSizeMedY;
				spawner.lightSizeMedY = lightSizeMedX;
			}
		}
		bool flag = false;
		if (!flag)
		{
			if (this.gc.lightingType == "Full" || this.gc.lightingType == "Med")
			{
				GameObject gameObject;
				if (this.gc.streamingWorld)
				{
					if (this.gc.streamingWorldController.lightReal2Iterator >= this.gc.streamingWorldController.lightReal2Count)
					{
						gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.spawnerMain.lightReal2Prefab, vector, Quaternion.Euler(0f, 0f, 0f));
						this.gc.streamingWorldController.lightReal2List.Add(gameObject);
						this.gc.streamingWorldController.lightReal2Count++;
					}
					this.gc.streamingWorldController.lightReal2List[this.gc.streamingWorldController.lightReal2Iterator].SetActive(true);
					gameObject = this.gc.streamingWorldController.lightReal2List[this.gc.streamingWorldController.lightReal2Iterator];
					if (gameObject.transform.position != vector)
					{
						gameObject.transform.position = vector;
					}
					this.gc.streamingWorldController.lightReal2Iterator++;
				}
				else
				{
					gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.spawnerMain.lightReal2Prefab, vector, Quaternion.Euler(0f, 0f, 0f));
				}
				LightReal component = gameObject.GetComponent<LightReal>();
				this.gc.spawnerMain.SetLightRealDetails(component, gameObject, spawner.startingChunk, startingChunkReal, spawner.lightSize, spawner.lightSizeMedX, spawner.lightSizeMedY, lightRealName);
				if (this.gc.streamingWorld)
				{
					component.StartLight();
				}
			}
		}
		if (this.gc.multiplayerMode)
		{
		}
		spawner.spawned = true;
	}
}
