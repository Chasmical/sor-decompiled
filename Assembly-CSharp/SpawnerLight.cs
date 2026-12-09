using System;
using System.Collections;
using Light2D;
using UnityEngine;

public class SpawnerLight : Spawner
{
	public int lightSize;

	private Color32 defaultColor;

	private Color32 labColor;

	private Color32 homeColor;

	private Color32 homeColorMayorVillage;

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

	private Color32 poolColorLighter;

	private Color32 zooColor;

	private Color32 lightBlueColor;

	private Color32 lightBlueColorMayorVillage;

	private Color32 homeColorUptown;

	private Color32 fireStationColor;

	private Color32 arenaRingColor;

	private Color32 lakeColor;

	private Color32 privateClubColor;

	private Color32 mallColor;

	protected override void Awake()
	{
		base.Awake();
		this.spawnerType = "Light";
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
		this.poolColorLighter = new Color32(144, 237, byte.MaxValue, 85);
		this.zooColor = new Color32(0, byte.MaxValue, 181, 85);
		this.lightBlueColor = new Color32(124, 151, 189, 180);
		this.lightBlueColorMayorVillage = new Color32(44, 106, 193, 180);
		this.homeColorUptown = new Color32(205, 173, 219, 85);
		this.homeColorMayorVillage = new Color32(212, 122, 244, 160);
		this.fireStationColor = new Color32(125, 87, 248, 111);
		this.arenaRingColor = new Color32(69, 93, 116, 200);
		this.arenaRingColor = new Color32(167, 76, 134, 200);
		this.lakeColor = new Color32(0, 213, byte.MaxValue, 85);
		this.privateClubColor = new Color32(163, 178, 110, 160);
		this.mallColor = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, 80);
		if (!this.gc.serverPlayer)
		{
			this.spawned = true;
			base.StartCoroutine(this.WaitToDestroy());
		}
	}

	private IEnumerator WaitToDestroy()
	{
		while (!this.gc.loadLevel.startedSetupMore)
		{
			yield return null;
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
		yield break;
	}

	public override void spawn(string lightRealName)
	{
		Chunk chunk = base.transform.parent.GetComponent<Chunk>();
		if (chunk == null)
		{
			chunk = base.transform.parent.transform.parent.GetComponent<Chunk>();
		}
		Vector3 vector = new Vector3(base.transform.position.x, base.transform.position.y, -0.5f);
		if (this.gc.switchVersion)
		{
			vector = new Vector3(base.transform.position.x, base.transform.position.y, -1.95f);
		}
		GameObject gameObject;
		if (this.gc.switchVersion)
		{
			gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.spawnerMain.lightReal2MedPrefab, vector, Quaternion.Euler(0f, 0f, 0f));
		}
		else
		{
			if (!(this.gc.lightingType == "Full") && !(this.gc.lightingType == "Med"))
			{
				return;
			}
			gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.spawnerMain.lightReal2Prefab, vector, Quaternion.Euler(0f, 0f, 0f));
		}
		LightReal component = gameObject.GetComponent<LightReal>();
		gameObject.name = string.Concat(new object[] { lightRealName, " (", component.lightRealID, ")" });
		if (!this.gc.consoleVersion)
		{
			component.transform.SetParent(this.gc.lightsNest.transform);
		}
		component.startingChunk = this.startingChunk;
		component.startingChunkReal = chunk;
		this.gc.lightRealsAmbientList.Add(component);
		component.curPosition = component.transform.position;
		component.curPosX = component.curPosition.x;
		component.curPosY = component.curPosition.y;
		if (this.gc.lightingType == "Full" || this.gc.lightingType == "Med")
		{
			LightSprite componentInChildren = component.GetComponentInChildren<LightSprite>();
			if (this.lightSize == 0)
			{
				this.lightSize = 2;
			}
			component.lightSize = this.lightSize;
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
				if (this.gc.levelTheme == 4)
				{
					component.lightReal2Color = this.homeColorUptown;
				}
				else if (this.gc.levelTheme == 5)
				{
					component.lightReal2Color = this.homeColorMayorVillage;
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
				if (this.gc.levelTheme == 5)
				{
					component.lightReal2Color = this.homeColorMayorVillage;
				}
				else
				{
					component.lightReal2Color = this.whiteColor;
				}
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
				if (this.gc.levelTheme == 5)
				{
					component.lightReal2Color = this.poolColorLighter;
				}
				else
				{
					component.lightReal2Color = this.poolColor;
				}
				break;
			case "ZooLight":
				component.lightReal2Color = this.zooColor;
				break;
			case "PrivateClubLight":
				component.lightReal2Color = this.privateClubColor;
				break;
			case "LightBlueLight":
				if (this.gc.levelTheme == 5)
				{
					component.lightReal2Color = this.lightBlueColorMayorVillage;
				}
				else
				{
					component.lightReal2Color = this.lightBlueColor;
				}
				break;
			case "FireStationLight":
				component.lightReal2Color = this.fireStationColor;
				break;
			case "ArenaRingLight":
				component.lightReal2Color = this.arenaRingColor;
				break;
			case "LakeLight":
				component.lightReal2Color = this.lakeColor;
				break;
			case "MallLight":
				component.lightReal2Color = this.mallColor;
				break;
			case "TVStationLight":
				component.lightReal2Color = this.mallColor;
				break;
			}
		}
		if (this.gc.multiplayerMode)
		{
		}
		this.spawned = true;
		global::UnityEngine.Object.Destroy(base.gameObject);
	}
}
