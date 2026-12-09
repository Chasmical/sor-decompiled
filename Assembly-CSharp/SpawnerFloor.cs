using System;
using System.Collections.Generic;
using UnityEngine;

public class SpawnerFloor : Spawner
{
	public int prison;

	public int floorLayer;

	public string direction;

	protected override void Awake()
	{
		base.Awake();
		this.spawnerType = "Floor";
	}

	public override void spawn(string floorName)
	{
		if (this.gc.levelTheme == 2 && floorName == "FlamePit")
		{
			floorName = "Hole";
		}
		Renderer component = base.transform.gameObject.GetComponent<Renderer>();
		float x = component.bounds.min.x;
		float x2 = component.bounds.max.x;
		float y = component.bounds.min.y;
		float y2 = component.bounds.max.y;
		int num = 0;
		int num2 = 0;
		List<TileData> list = new List<TileData>();
		List<GameObject> list2 = new List<GameObject>();
		List<Vector2> list3 = new List<Vector2>();
		if (floorName == "Water" && this.gc.loadLevel.WaterToIce())
		{
			floorName = "Ice";
		}
		for (float num3 = x + 0.32f; num3 < x2; num3 += 0.64f)
		{
			float num4 = y + 0.32f;
			while (num4 < y2)
			{
				int num5 = 0;
				num3 = Mathf.Round(num3 * 100f) / 100f;
				num4 = Mathf.Round(num4 * 100f) / 100f;
				this.tilemapFloors.GetTileAtPosition(new Vector2(num3, num4), out num, out num2);
				if (num > 159 || num2 > 159)
				{
					Debug.LogError(this + " (Floor) out of bounds in " + base.transform.parent.GetComponent<Chunk>());
					this.spawned = true;
					global::UnityEngine.Object.Destroy(base.gameObject);
					return;
				}
				floorMaterialType floorMaterialType = floorMaterialType.None;
				switch (floorName)
				{

					num5 = 0;
					floorMaterialType = floorMaterialType.None;
					break;
				case "Normal":
					if (this.gc.levelTheme == 3 || this.gc.levelTheme == 5)
					{
						num5 = 924;
					}
					else if (this.gc.levelTheme == 4)
					{
						num5 = 1184;
					}
					else
					{
						num5 = 110;
					}
					floorMaterialType = floorMaterialType.Normal;
					break;
				case "MetalFloor":
					num5 = 86;
					floorMaterialType = floorMaterialType.MetalFloor;
					break;
				case "GreyTile":
					num5 = 13;
					floorMaterialType = floorMaterialType.GreyTile;
					break;
				case "PurpleRug":
					num5 = 556;
					floorMaterialType = floorMaterialType.PurpleRug;
					break;
				case "BlueRug":
					num5 = 252;
					floorMaterialType = floorMaterialType.BlueRug;
					break;
				case "DarkBlueRug":
					num5 = 272;
					floorMaterialType = floorMaterialType.DarkBlueRug;
					break;
				case "GreenRug":
					num5 = 212;
					floorMaterialType = floorMaterialType.GreenRug;
					break;
				case "RedRug":
					num5 = 232;
					floorMaterialType = floorMaterialType.RedRug;
					break;
				case "BathroomTile":
					num5 = 46;
					floorMaterialType = floorMaterialType.BathroomTile;
					break;
				case "Checkerboard":
					num5 = 66;
					floorMaterialType = floorMaterialType.Checkerboard;
					break;
				case "Checkerboard2":
					num5 = 1356;
					floorMaterialType = floorMaterialType.Checkerboard2;
					break;
				case "OfficeFloor":
					num5 = 456;
					floorMaterialType = floorMaterialType.OfficeFloor;
					break;
				case "CasinoFloor":
					num5 = 152;
					floorMaterialType = floorMaterialType.CasinoFloor;
					break;
				case "HideoutFloor":
					num5 = 172;
					if (this.gc.levelTheme == 1)
					{
						num5 = 476;
					}
					floorMaterialType = floorMaterialType.HideoutFloor;
					break;
				case "BankFloor":
					if (this.gc.levelTheme == 5)
					{
						num5 = 1356;
					}
					else
					{
						num5 = 172;
					}
					floorMaterialType = floorMaterialType.BankFloor;
					break;
				case "HospitalFloor":
					num5 = 436;
					floorMaterialType = floorMaterialType.HospitalFloor;
					break;
				case "ArmoryFloor":
					num5 = 172;
					floorMaterialType = floorMaterialType.ArmoryFloor;
					break;
				case "PoliceStationFloor":
					num5 = 172;
					floorMaterialType = floorMaterialType.PoliceStationFloor;
					break;
				case "FactoryFloor":
					num5 = 476;
					floorMaterialType = floorMaterialType.FactoryFloor;
					break;
				case "DrugDenFloor":
					num5 = 496;
					floorMaterialType = floorMaterialType.DrugDenFloor;
					break;
				case "PrisonFloor":
					num5 = 536;
					floorMaterialType = floorMaterialType.PrisonFloor;
					break;
				case "CaveFloor":
					num5 = 736;
					floorMaterialType = floorMaterialType.CaveFloor;
					break;
				case "DirtFloor":
					num5 = 756;
					floorMaterialType = floorMaterialType.DirtFloor;
					break;
				case "Bathhouse":
					num5 = 824;
					floorMaterialType = floorMaterialType.Bathhouse;
					break;
				case "DanceFloor":
					num5 = 844;
					floorMaterialType = floorMaterialType.DanceFloor;
					break;
				case "Gym":
					num5 = 864;
					floorMaterialType = floorMaterialType.Gym;
					break;
				case "Mall":
					num5 = 884;
					floorMaterialType = floorMaterialType.Mall;
					break;
				case "Posh":
					num5 = 904;
					floorMaterialType = floorMaterialType.Posh;
					break;
				case "WoodClean":
					num5 = 924;
					floorMaterialType = floorMaterialType.WoodClean;
					break;
				case "WoodSlats":
					num5 = 944;
					floorMaterialType = floorMaterialType.WoodSlats;
					break;
				case "Bridge":
					floorMaterialType = floorMaterialType.Bridge;
					this.tileInfo.tileArray[num, num2].bridge = true;
					break;
				case "IceRink":
					num5 = 984;
					this.tileInfo.tileArray[num, num2].ice = true;
					floorMaterialType = floorMaterialType.IceRink;
					break;
				case "Pool":
					num5 = 1024;
					this.tileInfo.tileArray[num, num2].water = true;
					this.floorLayer = 2;
					floorMaterialType = floorMaterialType.Pool;
					list3.Add(new Vector2((float)num, (float)num2));
					break;
				case "Canal":
					if (!this.gc.canalHoles)
					{
						num5 = 1004;
						this.tileInfo.tileArray[num, num2].water = true;
						this.floorLayer = 0;
						floorMaterialType = floorMaterialType.Canal;
					}
					else
					{
						num5 = 1144;
						TileData tileData = this.tileInfo.tileArray[num, num2];
						tileData.hole = true;
						this.tilemapFloors.SetTile(num, num2, 0, 1);
						tileData.floorMaterialOffset = num5;
						tileData.floorMaterial = floorMaterialType.Hole;
						this.floorLayer = 0;
					}
					break;
				case "CityParkFloor":
					if (this.gc.levelTheme == 3)
					{
						num5 = 1416;
					}
					else if (this.gc.levelTheme == 5)
					{
						num5 = 1396;
					}
					else
					{
						num5 = 1044;
					}
					floorMaterialType = floorMaterialType.CityParkFloor;
					break;
				case "CleanTiles":
					num5 = 1064;
					floorMaterialType = floorMaterialType.CleanTiles;
					break;
				case "DirtyTiles":
					num5 = 1084;
					floorMaterialType = floorMaterialType.DirtyTiles;
					break;
				case "DanceFloorRaised":
					num5 = 1124;
					floorMaterialType = floorMaterialType.DanceFloorRaised;
					break;
				case "CleanTilesRaised":
					num5 = 1104;
					floorMaterialType = floorMaterialType.CleanTilesRaised;
					break;
				case "SmallTiles":
					num5 = 1164;
					floorMaterialType = floorMaterialType.SmallTiles;
					break;
				case "ElectronicPlates":
					num5 = 1184;
					floorMaterialType = floorMaterialType.ElectronicPlates;
					break;
				case "SolidPlates":
					num5 = 1204;
					floorMaterialType = floorMaterialType.SolidPlates;
					break;
				case "Facility":
					num5 = 1224;
					floorMaterialType = floorMaterialType.Facility;
					break;
				case "MetalPlates":
					num5 = 1244;
					floorMaterialType = floorMaterialType.MetalPlates;
					break;
				case "Muted":
					num5 = 1264;
					floorMaterialType = floorMaterialType.Muted;
					break;
				case "Hole":
					if (this.gc.levelTheme != 1 && this.gc.levelTheme != 2 && this.gc.levelTheme != 4 && this.gc.levelTheme != 5)
					{
						global::UnityEngine.Object.Destroy(base.gameObject);
						return;
					}
					num5 = 192;
					this.tileInfo.tileArray[num, num2].hole = true;
					this.floorLayer = 2;
					floorMaterialType = floorMaterialType.Hole;
					break;
				case "FlamePit":
					if (this.gc.levelTheme != 1)
					{
						global::UnityEngine.Object.Destroy(base.gameObject);
						return;
					}
					if (this.gc.serverPlayer)
					{
						ObjectReal objectReal = this.gc.spawnerMain.spawnObjectReal(new Vector2((float)num * 0.64f, (float)num2 * 0.64f), null, "FlameGrate");
						objectReal.extraVar = 1;
					}
					this.floorLayer = -1;
					this.tileInfo.tileArray[num, num2].dangerousToWalk = true;
					floorMaterialType = floorMaterialType.FlamePit;
					break;
				case "ConveyorBelt":
					if (this.gc.levelTheme != 1 && this.gc.levelTheme != 2 && (this.gc.levelTheme < 3 || !(base.transform.parent.GetComponent<Chunk>().description == "Mall")))
					{
						global::UnityEngine.Object.Destroy(base.gameObject);
						return;
					}
					num5 = 628;
					this.tileInfo.tileArray[num, num2].conveyorBelt = true;
					list.Add(this.tileInfo.tileArray[num, num2]);
					list2.Add(global::UnityEngine.Object.Instantiate<GameObject>(this.gc.spawnerMain.conveyorBeltImagePrefab, new Vector2((float)num * 0.64f, (float)num2 * 0.64f), Quaternion.Euler(0f, 0f, 0f)));
					this.floorLayer = 2;
					floorMaterialType = floorMaterialType.ConveyorBelt;
					break;
				case "Water":
					num5 = 688;
					this.tileInfo.tileArray[num, num2].water = true;
					this.tileInfo.tileArray[num, num2].organic = true;
					this.floorLayer = 2;
					floorMaterialType = floorMaterialType.Water;
					list3.Add(new Vector2((float)num, (float)num2));
					break;
				case "Ice":
					num5 = 712;
					this.tileInfo.tileArray[num, num2].ice = true;
					this.tileInfo.tileArray[num, num2].organic = true;
					this.floorLayer = 2;
					floorMaterialType = floorMaterialType.Ice;
					break;
				case "ArenaFloor":
					num5 = 712;
					this.tileInfo.tileArray[num, num2].arenaFloor = true;
					break;
				case "BrickIndoor":
					num5 = 1376;
					floorMaterialType = floorMaterialType.BrickIndoor;
					break;
				case "ClearFloor":
					floorMaterialType = floorMaterialType.ClearFloor;
					break;
				case "ClearFloor2":
					floorMaterialType = floorMaterialType.ClearFloor;
					break;
				}
				IL_0D17:
				if (floorName == "ClearFloor" || floorName == "ArenaFloor")
				{
					if (this.ownedByID != 55)
					{
						this.ownedByID = 88;
					}
					this.SetExtraFloorParams(num, num2, floorMaterialType);
				}
				else if (floorName == "ClearFloor2")
				{
					this.SetExtraFloorParams(num, num2, floorMaterialType);
				}
				else if (!(floorName == "Bridge"))
				{
					if (this.floorLayer == 0)
					{
						this.tilemapFloors.SetTile(num, num2, 0, 1);
						this.tileInfo.tileArray[num, num2].floorMaterialOffset = num5;
						this.SetExtraFloorParams(num, num2, floorMaterialType);
					}
					else if (this.floorLayer == 1)
					{
						this.tilemapFloors3.SetTile(num, num2, 0, 1);
						this.tileInfo.tileArray[num, num2].floorMaterialOffset3 = num5;
						this.tileInfo.tileArray[num, num2].floorMaterial3 = floorMaterialType;
						if (this.tileInfo.tileArray[num, num2].prison == 0)
						{
							this.tileInfo.tileArray[num, num2].prison = this.prison;
						}
					}
					else if (this.floorLayer == 2)
					{
						this.tilemapFloors4.SetTile(num, num2, 0, 1);
						this.tileInfo.tileArray[num, num2].floorMaterialOffset4 = num5;
						this.tileInfo.tileArray[num, num2].floorMaterial4 = floorMaterialType;
						if (this.tileInfo.tileArray[num, num2].prison == 0)
						{
							this.tileInfo.tileArray[num, num2].prison = this.prison;
						}
					}
				}
				num4 += 0.64f;
				continue;
				goto IL_0D17;
			}
		}
		this.spawned = true;
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.spawnerMain.floorPenaltyPrefab, base.transform.position, Quaternion.Euler(base.transform.eulerAngles.x, base.transform.eulerAngles.y, base.transform.eulerAngles.z));
		gameObject.transform.localScale = base.transform.localScale;
		gameObject.transform.SetParent(this.gc.floorPenaltiesNest.transform);
		this.gc.floorPenaltiesCount++;
		this.gc.floorPenaltiesList.Add(gameObject);
		if (floorName == "Hole" || (floorName == "Canal" && this.gc.canalHoles))
		{
			this.gc.spawnerMain.StartCoroutine(this.gc.spawnerMain.SpawnHoleLate(null, base.transform.position, base.transform.localScale, base.transform.rotation, true, false));
		}
		else if (floorName == "Water" || floorName == "Canal" || floorName == "Pool")
		{
			Chunk chunk = base.transform.parent.GetComponent<Chunk>();
			if (chunk == null)
			{
				chunk = base.transform.parent.transform.parent.GetComponent<Chunk>();
			}
			Water water = this.gc.spawnerMain.SpawnWater(null, base.transform.position, base.transform.localScale, base.transform.rotation, true, chunk);
			for (int i = 0; i < list3.Count; i++)
			{
				this.tileInfo.tileArray[(int)list3[i].x, (int)list3[i].y].waterReal = water;
				this.tileInfo.tileArray[(int)list3[i].x, (int)list3[i].y].waterRealID = water.UID;
			}
		}
		else if (!(floorName == "Ice"))
		{
			if (!(floorName == "Bridge") && !(floorName == "CityParkFloor"))
			{
				if (floorName == "ConveyorBelt")
				{
					Chunk chunk2 = base.transform.parent.GetComponent<Chunk>();
					if (chunk2 == null)
					{
						chunk2 = base.transform.parent.transform.parent.GetComponent<Chunk>();
					}
					string text = this.direction;
					string text2;
					if (text != null)
					{
						if (text == "N")
						{
							text2 = "N";
							goto IL_12C4;
						}
						if (text == "S")
						{
							text2 = "S";
							goto IL_12C4;
						}
						if (text == "E")
						{
							text2 = "E";
							goto IL_12C4;
						}
						if (text == "W")
						{
							text2 = "W";
							goto IL_12C4;
						}
					}
					text2 = "S";
					IL_12C4:
					if (chunk2.chunkDirX == "Reverse" && !this.skipRotations && text2 != null)
					{
						if (!(text2 == "N"))
						{
							if (!(text2 == "S"))
							{
								if (!(text2 == "E"))
								{
									if (text2 == "W")
									{
										text2 = "E";
									}
								}
								else
								{
									text2 = "W";
								}
							}
							else
							{
								text2 = "S";
							}
						}
						else
						{
							text2 = "N";
						}
					}
					if (chunk2.chunkDirY == "Reverse" && !this.skipRotations && text2 != null)
					{
						if (!(text2 == "N"))
						{
							if (!(text2 == "S"))
							{
								if (!(text2 == "E"))
								{
									if (text2 == "W")
									{
										text2 = "W";
									}
								}
								else
								{
									text2 = "E";
								}
							}
							else
							{
								text2 = "N";
							}
						}
						else
						{
							text2 = "S";
						}
					}
					if (chunk2.chunkRotate == 1 && !this.skipRotations && text2 != null)
					{
						if (!(text2 == "N"))
						{
							if (!(text2 == "S"))
							{
								if (!(text2 == "E"))
								{
									if (text2 == "W")
									{
										text2 = "S";
									}
								}
								else
								{
									text2 = "N";
								}
							}
							else
							{
								text2 = "E";
							}
						}
						else
						{
							text2 = "W";
						}
					}
					GameObject gameObject2 = this.gc.spawnerMain.SpawnConveyorBelt(null, base.transform.position, base.transform.localScale, base.transform.rotation, text2, true, chunk2).gameObject;
					ConveyorBelt component2 = gameObject2.GetComponent<ConveyorBelt>();
					for (int j = 0; j < list.Count; j++)
					{
						list[j].direction = text2;
						list2[j].transform.SetParent(gameObject2.transform);
						component2.imageList.Add(list2[j]);
					}
				}
				else
				{
					if (this.ownerID != 0 && this.ownedByID == 0)
					{
						this.ownedByID = this.ownerID;
					}
					else if (this.ownedByID == 0)
					{
						this.ownedByID = 1;
					}
					if (this.ownedByID != 0)
					{
						Vector3 vector = new Vector3(base.transform.position.x, base.transform.position.y, -0.7f);
						GameObject gameObject3 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.spawnerMain.ownerPropertyColliderPrefab, vector, Quaternion.Euler(0f, 0f, 0f));
						BoxCollider2D component3 = gameObject3.GetComponent<BoxCollider2D>();
						if (base.transform.rotation.z > 0f)
						{
							component3.size = new Vector2(base.transform.localScale.y * 0.64f, base.transform.localScale.x * 0.64f);
						}
						else
						{
							component3.size = new Vector2(base.transform.localScale.x * 0.64f, base.transform.localScale.y * 0.64f);
						}
						gameObject3.transform.SetParent(this.gc.floorPenaltiesNest.transform);
						this.gc.ownerPropertyList.Add(gameObject3);
					}
				}
			}
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	public void SetExtraFloorParams(int xPosition, int yPosition, floorMaterialType floorType)
	{
		TileData tileData = this.tileInfo.tileArray[xPosition, yPosition];
		if (tileData.owner == 88 && this.ownedByID != 88)
		{
			tileData.owner = 0;
		}
		if (tileData.owner != 0 && this.ownedByID == 88)
		{
			return;
		}
		if (this.ownerID != 0 && this.ownedByID == 0)
		{
			this.ownedByID = this.ownerID;
		}
		else if (this.ownedByID == 0)
		{
			this.ownedByID = 1;
		}
		tileData.owner = this.ownedByID;
		if (tileData.prison == 0)
		{
			tileData.prison = this.prison;
		}
		tileData.floorMaterial = floorType;
	}
}
