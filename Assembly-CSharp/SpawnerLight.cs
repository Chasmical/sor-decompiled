using System;
using Light2D;
using UnityEngine;

public class SpawnerLight : Spawner
{
	public int lightSize;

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
		if (!this.gc.serverPlayer)
		{
			this.spawned = true;
			global::UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	public override void spawn(string lightRealName)
	{
		Vector3 vector = new Vector3(base.transform.position.x, base.transform.position.y, -0.5f);
		GameObject gameObject;
		if (this.gc.lightingType == "Full")
		{
			gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.spawnerMain.lightReal2Prefab, vector, Quaternion.Euler(0f, 0f, 0f));
		}
		else
		{
			if (!(this.gc.lightingType == "Med"))
			{
				return;
			}
			gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.spawnerMain.lightRealPrefab, vector, Quaternion.Euler(0f, 0f, 0f));
		}
		LightReal component = gameObject.GetComponent<LightReal>();
		gameObject.name = string.Concat(new object[] { lightRealName, " (", component.lightRealID, ")" });
		component.transform.parent = this.gc.lightsNest.transform;
		component.startingChunk = this.startingChunk;
		this.gc.lightRealsAmbientList.Add(component);
		component.curPosition = component.transform.position;
		component.curPosX = component.curPosition.x;
		component.curPosY = component.curPosition.y;
		if (this.gc.lightingType == "Full")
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
				component.lightReal2Color = this.homeColor;
				break;
			case "KitchenLight":
				component.lightReal2Color = this.whiteColor;
				break;
			case "OfficeLight":
				componentInChildren.Color = this.whiteColor;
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
			}
		}
		else if (this.gc.lightingType == "Med")
		{
			Light component2 = component.GetComponent<Light>();
			component2.range = 15f;
			component2.transform.position = new Vector3(component2.transform.position.x, component2.transform.position.y, -1.5f);
			if (lightRealName != null)
			{
				if (!(lightRealName == "DefaultLight"))
				{
					if (!(lightRealName == "RedLight"))
					{
						if (!(lightRealName == "LabLight"))
						{
							if (!(lightRealName == "HomeLight"))
							{
								if (lightRealName == "ShadyInteriorLight")
								{
									component2.color = this.gc.Choose<Color>(this.redColor, this.pinkColor, new Color[] { this.blueColor, this.purpleColor, this.cyanColor });
								}
							}
							else
							{
								component2.color = this.homeColor;
							}
						}
						else
						{
							component2.color = this.labColor;
						}
					}
					else
					{
						component2.color = Color.red;
					}
				}
				else
				{
					component2.color = this.defaultColor;
				}
			}
		}
		if (this.gc.multiplayerMode)
		{
		}
		this.spawned = true;
		global::UnityEngine.Object.Destroy(base.gameObject);
	}
}
