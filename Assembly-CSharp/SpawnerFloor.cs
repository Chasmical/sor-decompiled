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
			for (float num4 = y + 0.32f; num4 < y2; num4 += 0.64f)
			{
				int num5 = 0;
				num3 = Mathf.Round(num3 * 100f) / 100f;
				num4 = Mathf.Round(num4 * 100f) / 100f;
				this.tilemapFloors.GetTileAtPosition(new Vector2(num3, num4), out num, out num2);
				if (num > 159 || num2 > 159)
				{
					string text = ((this != null) ? this.ToString() : null);
					string text2 = " (Floor) out of bounds in ";
					Chunk component2 = base.transform.parent.GetComponent<Chunk>();
					Debug.LogError(text + text2 + ((component2 != null) ? component2.ToString() : null));
					this.spawned = true;
					global::UnityEngine.Object.Destroy(base.gameObject);
					return;
				}
				floorMaterialType floorMaterialType = floorMaterialType.None;
				if (floorName != null)
				{
					uint num6 = <PrivateImplementationDetails>.ComputeStringHash(floorName);
					if (num6 <= 1818234084U)
					{
						if (num6 <= 897951752U)
						{
							if (num6 <= 254252433U)
							{
								if (num6 <= 165498750U)
								{
									if (num6 != 52268674U)
									{
										if (num6 != 67859187U)
										{
											if (num6 == 165498750U)
											{
												if (floorName == "ArenaFloor")
												{
													num5 = 712;
													this.tileInfo.tileArray[num, num2].arenaFloor = true;
												}
											}
										}
										else if (floorName == "CleanTilesRaised")
										{
											num5 = 1104;
											floorMaterialType = floorMaterialType.CleanTilesRaised;
										}
									}
									else if (floorName == "Checkerboard2")
									{
										num5 = 1356;
										floorMaterialType = floorMaterialType.Checkerboard2;
									}
								}
								else if (num6 != 189025099U)
								{
									if (num6 != 218253403U)
									{
										if (num6 == 254252433U)
										{
											if (floorName == "WoodClean")
											{
												num5 = 924;
												floorMaterialType = floorMaterialType.WoodClean;
											}
										}
									}
									else if (floorName == "HideoutFloor")
									{
										num5 = 172;
										if (this.gc.levelTheme == 1)
										{
											num5 = 476;
										}
										floorMaterialType = floorMaterialType.HideoutFloor;
									}
								}
								else if (floorName == "CleanTiles")
								{
									num5 = 1064;
									floorMaterialType = floorMaterialType.CleanTiles;
								}
							}
							else if (num6 <= 513043802U)
							{
								if (num6 != 402416612U)
								{
									if (num6 != 437112945U)
									{
										if (num6 == 513043802U)
										{
											if (floorName == "ClearFloor2")
											{
												floorMaterialType = floorMaterialType.ClearFloor;
											}
										}
									}
									else if (floorName == "SmallTiles")
									{
										num5 = 1164;
										floorMaterialType = floorMaterialType.SmallTiles;
									}
								}
								else if (floorName == "CasinoFloor")
								{
									num5 = 152;
									floorMaterialType = floorMaterialType.CasinoFloor;
								}
							}
							else if (num6 <= 787650411U)
							{
								if (num6 != 618204947U)
								{
									if (num6 == 787650411U)
									{
										if (floorName == "Hole")
										{
											if (this.gc.levelTheme != 1 && this.gc.levelTheme != 2 && this.gc.levelTheme != 4 && this.gc.levelTheme != 5 && (!base.transform.parent.GetComponent<Chunk>().userCreated || !(base.transform.parent.GetComponent<Chunk>().description != "Hideout")))
											{
												global::UnityEngine.Object.Destroy(base.gameObject);
												return;
											}
											num5 = 192;
											this.tileInfo.tileArray[num, num2].hole = true;
											this.floorLayer = 2;
											floorMaterialType = floorMaterialType.Hole;
										}
									}
								}
								else if (floorName == "PurpleRug")
								{
									num5 = 556;
									floorMaterialType = floorMaterialType.PurpleRug;
								}
							}
							else if (num6 != 806979124U)
							{
								if (num6 == 897951752U)
								{
									if (floorName == "DrugDenFloor")
									{
										num5 = 496;
										floorMaterialType = floorMaterialType.DrugDenFloor;
									}
								}
							}
							else if (floorName == "DirtyTiles")
							{
								num5 = 1084;
								floorMaterialType = floorMaterialType.DirtyTiles;
							}
						}
						else if (num6 <= 1460109857U)
						{
							if (num6 <= 1082511305U)
							{
								if (num6 != 901913932U)
								{
									if (num6 != 972091741U)
									{
										if (num6 == 1082511305U)
										{
											if (floorName == "BrickIndoor")
											{
												num5 = 1376;
												floorMaterialType = floorMaterialType.BrickIndoor;
											}
										}
									}
									else if (floorName == "FlamePit")
									{
										if (this.gc.levelTheme != 1 && (!base.transform.parent.GetComponent<Chunk>().userCreated || !(base.transform.parent.GetComponent<Chunk>().description != "Hideout")))
										{
											global::UnityEngine.Object.Destroy(base.gameObject);
											return;
										}
										if (this.gc.serverPlayer)
										{
											this.gc.spawnerMain.spawnObjectReal(new Vector2((float)num * 0.64f, (float)num2 * 0.64f), null, "FlameGrate").extraVar = 1;
										}
										this.floorLayer = -1;
										this.tileInfo.tileArray[num, num2].dangerousToWalk = true;
										floorMaterialType = floorMaterialType.FlamePit;
									}
								}
								else if (floorName == "ClearFloor")
								{
									floorMaterialType = floorMaterialType.ClearFloor;
								}
							}
							else if (num6 <= 1367164187U)
							{
								if (num6 != 1355086750U)
								{
									if (num6 == 1367164187U)
									{
										if (floorName == "Mall")
										{
											num5 = 884;
											floorMaterialType = floorMaterialType.Mall;
										}
									}
								}
								else if (floorName == "DanceFloorRaised")
								{
									num5 = 1124;
									floorMaterialType = floorMaterialType.DanceFloorRaised;
								}
							}
							else if (num6 != 1403901537U)
							{
								if (num6 == 1460109857U)
								{
									if (floorName == "OfficeFloor")
									{
										num5 = 456;
										floorMaterialType = floorMaterialType.OfficeFloor;
									}
								}
							}
							else if (floorName == "MetalPlates")
							{
								num5 = 1244;
								floorMaterialType = floorMaterialType.MetalPlates;
							}
						}
						else if (num6 <= 1596125142U)
						{
							if (num6 != 1490954098U)
							{
								if (num6 != 1539189662U)
								{
									if (num6 == 1596125142U)
									{
										if (floorName == "ElectronicPlates")
										{
											num5 = 1184;
											floorMaterialType = floorMaterialType.ElectronicPlates;
										}
									}
								}
								else if (floorName == "RedRug")
								{
									num5 = 232;
									floorMaterialType = floorMaterialType.RedRug;
								}
							}
							else if (floorName == "Normal")
							{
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
							}
						}
						else if (num6 <= 1718579518U)
						{
							if (num6 != 1652927625U)
							{
								if (num6 == 1718579518U)
								{
									if (floorName == "GreenRug")
									{
										num5 = 212;
										floorMaterialType = floorMaterialType.GreenRug;
									}
								}
							}
							else if (floorName == "SolidPlates")
							{
								num5 = 1204;
								floorMaterialType = floorMaterialType.SolidPlates;
							}
						}
						else if (num6 != 1771158778U)
						{
							if (num6 == 1818234084U)
							{
								if (floorName == "Bathhouse")
								{
									num5 = 824;
									floorMaterialType = floorMaterialType.Bathhouse;
								}
							}
						}
						else if (floorName == "MetalFloor")
						{
							num5 = 86;
							floorMaterialType = floorMaterialType.MetalFloor;
						}
					}
					else if (num6 <= 2831163851U)
					{
						if (num6 <= 2299846656U)
						{
							if (num6 <= 2139095816U)
							{
								if (num6 != 2076307702U)
								{
									if (num6 != 2113392772U)
									{
										if (num6 == 2139095816U)
										{
											if (floorName == "PrisonFloor")
											{
												num5 = 536;
												floorMaterialType = floorMaterialType.PrisonFloor;
											}
										}
									}
									else if (floorName == "Checkerboard")
									{
										num5 = 66;
										floorMaterialType = floorMaterialType.Checkerboard;
									}
								}
								else if (floorName == "IceRink")
								{
									num5 = 984;
									this.tileInfo.tileArray[num, num2].ice = true;
									floorMaterialType = floorMaterialType.IceRink;
								}
							}
							else if (num6 <= 2177518981U)
							{
								if (num6 != 2166136261U)
								{
									if (num6 == 2177518981U)
									{
										if (floorName == "ConveyorBelt")
										{
											if (this.gc.levelTheme != 1 && this.gc.levelTheme != 2 && (this.gc.levelTheme < 3 || !(base.transform.parent.GetComponent<Chunk>().description == "Mall")) && (!base.transform.parent.GetComponent<Chunk>().userCreated || !(base.transform.parent.GetComponent<Chunk>().description != "Hideout")))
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
										}
									}
								}
								else if (floorName != null)
								{
									if (floorName.Length == 0)
									{
										num5 = 0;
										floorMaterialType = floorMaterialType.None;
									}
								}
							}
							else if (num6 != 2261389733U)
							{
								if (num6 == 2299846656U)
								{
									if (floorName == "Canal")
									{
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
									}
								}
							}
							else if (floorName == "FactoryFloor")
							{
								num5 = 476;
								floorMaterialType = floorMaterialType.FactoryFloor;
							}
						}
						else if (num6 <= 2454907322U)
						{
							if (num6 != 2350041748U)
							{
								if (num6 != 2377549183U)
								{
									if (num6 == 2454907322U)
									{
										if (floorName == "DanceFloor")
										{
											num5 = 844;
											floorMaterialType = floorMaterialType.DanceFloor;
										}
									}
								}
								else if (floorName == "HospitalFloor")
								{
									num5 = 436;
									floorMaterialType = floorMaterialType.HospitalFloor;
								}
							}
							else if (floorName == "CityParkFloor")
							{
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
							}
						}
						else if (num6 <= 2648559392U)
						{
							if (num6 != 2492018734U)
							{
								if (num6 == 2648559392U)
								{
									if (floorName == "Gym")
									{
										num5 = 864;
										floorMaterialType = floorMaterialType.Gym;
									}
								}
							}
							else if (floorName == "CaveFloor")
							{
								num5 = 736;
								floorMaterialType = floorMaterialType.CaveFloor;
							}
						}
						else if (num6 != 2722002328U)
						{
							if (num6 == 2831163851U)
							{
								if (floorName == "ArmoryFloor")
								{
									num5 = 172;
									floorMaterialType = floorMaterialType.ArmoryFloor;
								}
							}
						}
						else if (floorName == "Facility")
						{
							num5 = 1224;
							floorMaterialType = floorMaterialType.Facility;
						}
					}
					else if (num6 <= 3593819824U)
					{
						if (num6 <= 3141381387U)
						{
							if (num6 != 2891495042U)
							{
								if (num6 != 2986347453U)
								{
									if (num6 == 3141381387U)
									{
										if (floorName == "BankFloor")
										{
											if (this.gc.levelTheme == 5)
											{
												num5 = 1356;
											}
											else
											{
												num5 = 172;
											}
											floorMaterialType = floorMaterialType.BankFloor;
										}
									}
								}
								else if (floorName == "BlueRug")
								{
									num5 = 252;
									floorMaterialType = floorMaterialType.BlueRug;
								}
							}
							else if (floorName == "GreyTile")
							{
								num5 = 13;
								floorMaterialType = floorMaterialType.GreyTile;
							}
						}
						else if (num6 <= 3575277104U)
						{
							if (num6 != 3569837395U)
							{
								if (num6 == 3575277104U)
								{
									if (floorName == "Muted")
									{
										num5 = 1264;
										floorMaterialType = floorMaterialType.Muted;
									}
								}
							}
							else if (floorName == "Posh")
							{
								num5 = 904;
								floorMaterialType = floorMaterialType.Posh;
							}
						}
						else if (num6 != 3580699424U)
						{
							if (num6 == 3593819824U)
							{
								if (floorName == "Water")
								{
									num5 = 688;
									this.tileInfo.tileArray[num, num2].water = true;
									this.tileInfo.tileArray[num, num2].organic = true;
									this.floorLayer = 2;
									floorMaterialType = floorMaterialType.Water;
									list3.Add(new Vector2((float)num, (float)num2));
								}
							}
						}
						else if (floorName == "Ice")
						{
							num5 = 712;
							this.tileInfo.tileArray[num, num2].ice = true;
							this.tileInfo.tileArray[num, num2].organic = true;
							this.floorLayer = 2;
							floorMaterialType = floorMaterialType.Ice;
						}
					}
					else if (num6 <= 3723107414U)
					{
						if (num6 != 3625141040U)
						{
							if (num6 != 3646548189U)
							{
								if (num6 == 3723107414U)
								{
									if (floorName == "DirtFloor")
									{
										num5 = 756;
										floorMaterialType = floorMaterialType.DirtFloor;
									}
								}
							}
							else if (floorName == "DarkBlueRug")
							{
								num5 = 272;
								floorMaterialType = floorMaterialType.DarkBlueRug;
							}
						}
						else if (floorName == "Bridge")
						{
							floorMaterialType = floorMaterialType.Bridge;
							this.tileInfo.tileArray[num, num2].bridge = true;
						}
					}
					else if (num6 <= 4173140131U)
					{
						if (num6 != 3811379713U)
						{
							if (num6 == 4173140131U)
							{
								if (floorName == "Pool")
								{
									num5 = 1024;
									this.tileInfo.tileArray[num, num2].water = true;
									this.floorLayer = 2;
									floorMaterialType = floorMaterialType.Pool;
									list3.Add(new Vector2((float)num, (float)num2));
								}
							}
						}
						else if (floorName == "PoliceStationFloor")
						{
							num5 = 172;
							floorMaterialType = floorMaterialType.PoliceStationFloor;
						}
					}
					else if (num6 != 4198897059U)
					{
						if (num6 == 4278808183U)
						{
							if (floorName == "BathroomTile")
							{
								num5 = 46;
								floorMaterialType = floorMaterialType.BathroomTile;
							}
						}
					}
					else if (floorName == "WoodSlats")
					{
						num5 = 944;
						floorMaterialType = floorMaterialType.WoodSlats;
					}
				}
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
			}
		}
		this.spawned = true;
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
		else if (!(floorName == "Ice") && !(floorName == "Bridge") && !(floorName == "CityParkFloor"))
		{
			if (floorName == "ConveyorBelt")
			{
				Chunk chunk2 = base.transform.parent.GetComponent<Chunk>();
				if (chunk2 == null)
				{
					chunk2 = base.transform.parent.transform.parent.GetComponent<Chunk>();
				}
				string text3 = this.direction;
				string text4;
				if (text3 != null)
				{
					if (text3 == "N")
					{
						text4 = "N";
						goto IL_161E;
					}
					if (text3 == "S")
					{
						text4 = "S";
						goto IL_161E;
					}
					if (text3 == "E")
					{
						text4 = "E";
						goto IL_161E;
					}
					if (text3 == "W")
					{
						text4 = "W";
						goto IL_161E;
					}
				}
				text4 = "S";
				IL_161E:
				if (chunk2.chunkDirX == "Reverse" && !this.skipRotations && text4 != null)
				{
					if (!(text4 == "N"))
					{
						if (!(text4 == "S"))
						{
							if (!(text4 == "E"))
							{
								if (text4 == "W")
								{
									text4 = "E";
								}
							}
							else
							{
								text4 = "W";
							}
						}
						else
						{
							text4 = "S";
						}
					}
					else
					{
						text4 = "N";
					}
				}
				if (chunk2.chunkDirY == "Reverse" && !this.skipRotations && text4 != null)
				{
					if (!(text4 == "N"))
					{
						if (!(text4 == "S"))
						{
							if (!(text4 == "E"))
							{
								if (text4 == "W")
								{
									text4 = "W";
								}
							}
							else
							{
								text4 = "E";
							}
						}
						else
						{
							text4 = "N";
						}
					}
					else
					{
						text4 = "S";
					}
				}
				if (chunk2.chunkRotate == 1 && !this.skipRotations && text4 != null)
				{
					if (!(text4 == "N"))
					{
						if (!(text4 == "S"))
						{
							if (!(text4 == "E"))
							{
								if (text4 == "W")
								{
									text4 = "S";
								}
							}
							else
							{
								text4 = "N";
							}
						}
						else
						{
							text4 = "E";
						}
					}
					else
					{
						text4 = "W";
					}
				}
				GameObject gameObject = this.gc.spawnerMain.SpawnConveyorBelt(null, base.transform.position, base.transform.localScale, base.transform.rotation, text4, true, chunk2).gameObject;
				ConveyorBelt component3 = gameObject.GetComponent<ConveyorBelt>();
				for (int j = 0; j < list.Count; j++)
				{
					list[j].direction = text4;
					list2[j].transform.SetParent(gameObject.transform);
					component3.imageList.Add(list2[j]);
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
					GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.spawnerMain.ownerPropertyColliderPrefab, vector, Quaternion.Euler(0f, 0f, 0f));
					BoxCollider2D component4 = gameObject2.GetComponent<BoxCollider2D>();
					if (base.transform.rotation.z > 0f)
					{
						component4.size = new Vector2(base.transform.localScale.y * 0.64f, base.transform.localScale.x * 0.64f);
					}
					else
					{
						component4.size = new Vector2(base.transform.localScale.x * 0.64f, base.transform.localScale.y * 0.64f);
					}
					gameObject2.transform.SetParent(this.gc.floorPenaltiesNest.transform);
					this.gc.ownerPropertyList.Add(gameObject2);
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
