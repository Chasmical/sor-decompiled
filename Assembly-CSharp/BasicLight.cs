using System;
using Light2D;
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
			return;
		}
		Vector3 vector = new Vector3(myPos.x, myPos.y, -0.5f);
		if (this.gc.lightingType == "Full" || this.gc.lightingType == "Med")
		{
			GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.spawnerMain.lightReal2Prefab, vector, Quaternion.Euler(0f, 0f, 0f));
			LightReal component = gameObject.GetComponent<LightReal>();
			gameObject.name = string.Concat(new object[] { lightRealName, " (", component.lightRealID, ")" });
			component.transform.SetParent(this.gc.lightsNest.transform);
			component.startingChunk = spawner.startingChunk;
			this.gc.lightRealsAmbientList.Add(component);
			component.curPosition = component.transform.position;
			component.curPosX = component.curPosition.x;
			component.curPosY = component.curPosition.y;
			if (this.gc.lightingType == "Full" || this.gc.lightingType == "Med")
			{
				LightSprite componentInChildren = component.GetComponentInChildren<LightSprite>();
				if (spawner.lightSize == 0)
				{
					spawner.lightSize = 2;
				}
				component.lightSize = spawner.lightSize;
				switch (lightRealName)
				{
				case "DefaultLight":
					component.lightReal2Color = this.defaultColor;
					break;
				case "RedLight":
					component.lightReal2Color = this.redColor;
					break;
				case "WhiteLight":
					component.lightReal2Color = this.whiteColor;
					break;
				case "PinkLight":
					component.lightReal2Color = this.pinkColor;
					break;
				case "PinkWhiteLight":
					component.lightReal2Color = this.pinkWhiteColor;
					break;
				case "BlueLight":
					component.lightReal2Color = this.blueColor;
					break;
				case "PurpleLight":
					component.lightReal2Color = this.purpleColor;
					break;
				case "CyanLight":
					component.lightReal2Color = this.cyanColor;
					break;
				case "GreenLight":
					component.lightReal2Color = this.greenColor;
					break;
				case "CyanGreenLight":
					component.lightReal2Color = this.cyanGreenColor;
					break;
				case "LabLight":
					component.lightReal2Color = this.labColor;
					break;
				case "HomeLight":
					if (this.gc.levelTheme == 4 || this.gc.levelTheme == 5)
					{
						component.lightReal2Color = this.homeColorUptown;
					}
					else
					{
						component.lightReal2Color = this.homeColor;
					}
					break;
				case "KitchenLight":
					component.lightReal2Color = this.whiteColor;
					break;
				case "OfficeLight":
					component.lightReal2Color = this.whiteColor;
					break;
				case "HospitalLight":
					component.lightReal2Color = this.whiteColor;
					break;
				case "BankLight":
					component.lightReal2Color = this.whiteColor;
					break;
				case "GraveyardLight":
					component.lightReal2Color = this.cyanColor;
					break;
				case "FarmLight":
					component.lightReal2Color = this.homeColor;
					component.fancyLight.Sprite = component.pointLightSpecial;
					break;
				case "PoolLight":
					component.lightReal2Color = this.poolColor;
					break;
				case "ZooLight":
					component.lightReal2Color = this.zooColor;
					break;
				case "PrivateClubLight":
					component.lightReal2Color = this.homeColor;
					break;
				case "LightBlueLight":
					component.lightReal2Color = this.lightBlueColor;
					break;
				case "FireStationLight":
					component.lightReal2Color = this.fireStationColor;
					break;
				}
			}
			if (this.gc.multiplayerMode)
			{
			}
			spawner.spawned = true;
			return;
		}
	}
}
