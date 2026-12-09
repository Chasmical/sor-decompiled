using System;
using System.Collections.Generic;
using UnityEngine;

public class BasicFloor : MonoBehaviour
{
	private GameController gc;

	public RandomSelection rnd;

	public GameObject chunkPrefab;

	public LoadLevel loadLevel;

	public TileInfo tileInfo;

	public tk2dTileMap tilemapWalls;

	public tk2dTileMap tilemapFloors;

	public tk2dTileMap tilemapFloors2;

	public tk2dTileMap tilemapFloors3;

	public tk2dTileMap tilemapFloors4;

	public void GetInfo()
	{
		this.gc = GameController.gameController;
		this.rnd = this.gc.scriptObject.GetComponent<RandomSelection>();
		this.loadLevel = this.gc.scriptObject.GetComponent<LoadLevel>();
		this.tileInfo = this.gc.scriptObject.GetComponent<TileInfo>();
		this.tilemapWalls = this.tileInfo.tilemapWalls;
		this.tilemapFloors = this.tileInfo.tilemapFloors;
		this.tilemapFloors2 = this.tileInfo.tilemapFloors2;
		this.tilemapFloors3 = this.tileInfo.tilemapFloors3;
		this.tilemapFloors4 = this.tileInfo.tilemapFloors4;
	}

	public void Spawn(SpawnerBasic spawner, string floorName, Vector2 myPos, Vector2 myScale, Chunk startingChunkReal)
	{
		if (this.gc.levelTheme == 2 && floorName == "FlamePit")
		{
			floorName = "Hole";
		}
		float num = myPos.x - myScale.x / 2f * 0.64f;
		float num2 = myPos.x + myScale.x / 2f * 0.64f;
		float num3 = myPos.y - myScale.y / 2f * 0.64f;
		float num4 = myPos.y + myScale.y / 2f * 0.64f;
		int num5 = 0;
		int num6 = 0;
		List<TileData> list = new List<TileData>();
		List<GameObject> list2 = new List<GameObject>();
		List<Vector2> list3 = new List<Vector2>();
		if (floorName == "Water" && this.gc.loadLevel.WaterToIce())
		{
			floorName = "Ice";
		}
		for (float num7 = num + 0.32f; num7 < num2; num7 += 0.64f)
		{
			for (float num8 = num3 + 0.32f; num8 < num4; num8 += 0.64f)
			{
				int num9 = 0;
				num7 = Mathf.Round(num7 * 100f) / 100f;
				num8 = Mathf.Round(num8 * 100f) / 100f;
				TileData[,] array = this.gc.tileInfo.tileArray;
				if (this.gc.streamingWorld)
				{
					float num10 = num7 - 0.64f;
					float num11 = num8 - 0.64f;
					int num12 = (int)((num10 + 0.32f) / 0.64f);
					int num13 = (int)((num11 + 0.32f) / 0.64f);
					this.gc.tileInfo.GetTileArray(num12, num13);
					StreamingTileArray curStreamingTileArray = this.gc.tileInfo.curStreamingTileArray;
					this.tilemapFloors = curStreamingTileArray.streamingTileMaps.tilemapFloors;
					this.tilemapFloors2 = curStreamingTileArray.streamingTileMaps.tilemapFloors2;
					this.tilemapFloors3 = curStreamingTileArray.streamingTileMaps.tilemapFloors3;
					this.tilemapFloors4 = curStreamingTileArray.streamingTileMaps.tilemapFloors4;
					array = curStreamingTileArray.tileArray;
					this.gc.tileInfo.curStreamingTileArray = null;
				}
				this.tilemapFloors.GetTileAtPosition(new Vector2(num7, num8), out num5, out num6);
				if (this.gc.streamingWorld)
				{
					num5--;
					num6--;
				}
				if (num5 > 159 || num6 > 159)
				{
					Debug.LogError(((this != null) ? this.ToString() : null) + " (Floor) out of bounds in " + ((startingChunkReal != null) ? startingChunkReal.ToString() : null));
					spawner.spawned = true;
					return;
				}
				floorMaterialType floorMaterialType = floorMaterialType.None;
				if (floorName != null)
				{
					uint num14 = <PrivateImplementationDetails>.ComputeStringHash(floorName);
					if (num14 <= 1818234084U)
					{
						if (num14 <= 897951752U)
						{
							if (num14 <= 254252433U)
							{
								if (num14 <= 165498750U)
								{
									if (num14 != 52268674U)
									{
										if (num14 != 67859187U)
										{
											if (num14 == 165498750U)
											{
												if (floorName == "ArenaFloor")
												{
													num9 = 712;
													array[num5, num6].arenaFloor = true;
												}
											}
										}
										else if (floorName == "CleanTilesRaised")
										{
											num9 = 1104;
											floorMaterialType = floorMaterialType.CleanTilesRaised;
										}
									}
									else if (floorName == "Checkerboard2")
									{
										num9 = 1356;
										floorMaterialType = floorMaterialType.Checkerboard2;
									}
								}
								else if (num14 != 189025099U)
								{
									if (num14 != 218253403U)
									{
										if (num14 == 254252433U)
										{
											if (floorName == "WoodClean")
											{
												num9 = 924;
												floorMaterialType = floorMaterialType.WoodClean;
											}
										}
									}
									else if (floorName == "HideoutFloor")
									{
										num9 = 172;
										if (this.gc.levelTheme == 1)
										{
											num9 = 476;
										}
										floorMaterialType = floorMaterialType.HideoutFloor;
									}
								}
								else if (floorName == "CleanTiles")
								{
									num9 = 1064;
									floorMaterialType = floorMaterialType.CleanTiles;
								}
							}
							else if (num14 <= 513043802U)
							{
								if (num14 != 402416612U)
								{
									if (num14 != 437112945U)
									{
										if (num14 == 513043802U)
										{
											if (floorName == "ClearFloor2")
											{
												floorMaterialType = floorMaterialType.ClearFloor;
											}
										}
									}
									else if (floorName == "SmallTiles")
									{
										num9 = 1164;
										floorMaterialType = floorMaterialType.SmallTiles;
									}
								}
								else if (floorName == "CasinoFloor")
								{
									num9 = 152;
									floorMaterialType = floorMaterialType.CasinoFloor;
								}
							}
							else if (num14 <= 787650411U)
							{
								if (num14 != 618204947U)
								{
									if (num14 == 787650411U)
									{
										if (floorName == "Hole")
										{
											if (this.gc.levelTheme != 1 && this.gc.levelTheme != 2 && this.gc.levelTheme != 4 && this.gc.levelTheme != 5 && (!startingChunkReal.userCreated || !(startingChunkReal.description != "Hideout")))
											{
												return;
											}
											num9 = 192;
											array[num5, num6].hole = true;
											spawner.floorLayer = 2;
											floorMaterialType = floorMaterialType.Hole;
										}
									}
								}
								else if (floorName == "PurpleRug")
								{
									num9 = 556;
									floorMaterialType = floorMaterialType.PurpleRug;
								}
							}
							else if (num14 != 806979124U)
							{
								if (num14 == 897951752U)
								{
									if (floorName == "DrugDenFloor")
									{
										num9 = 496;
										floorMaterialType = floorMaterialType.DrugDenFloor;
									}
								}
							}
							else if (floorName == "DirtyTiles")
							{
								num9 = 1084;
								floorMaterialType = floorMaterialType.DirtyTiles;
							}
						}
						else if (num14 <= 1460109857U)
						{
							if (num14 <= 1082511305U)
							{
								if (num14 != 901913932U)
								{
									if (num14 != 972091741U)
									{
										if (num14 == 1082511305U)
										{
											if (floorName == "BrickIndoor")
											{
												num9 = 1376;
												floorMaterialType = floorMaterialType.BrickIndoor;
											}
										}
									}
									else if (floorName == "FlamePit")
									{
										if (this.gc.levelTheme != 1 && (!startingChunkReal.userCreated || !(startingChunkReal.description != "Hideout")))
										{
											return;
										}
										if (this.gc.serverPlayer)
										{
											ObjectReal objectReal = this.gc.spawnerMain.spawnObjectReal(new Vector2((float)num5 * 0.64f, (float)num6 * 0.64f), null, "FlameGrate");
											objectReal.extraVar = 1;
											objectReal.startingChunkReal = startingChunkReal;
											if (startingChunkReal != null)
											{
												objectReal.hasStartingChunkReal = true;
											}
										}
										spawner.floorLayer = -1;
										array[num5, num6].dangerousToWalk = true;
										floorMaterialType = floorMaterialType.FlamePit;
									}
								}
								else if (floorName == "ClearFloor")
								{
									floorMaterialType = floorMaterialType.ClearFloor;
								}
							}
							else if (num14 <= 1367164187U)
							{
								if (num14 != 1355086750U)
								{
									if (num14 == 1367164187U)
									{
										if (floorName == "Mall")
										{
											num9 = 884;
											floorMaterialType = floorMaterialType.Mall;
										}
									}
								}
								else if (floorName == "DanceFloorRaised")
								{
									num9 = 1124;
									floorMaterialType = floorMaterialType.DanceFloorRaised;
								}
							}
							else if (num14 != 1403901537U)
							{
								if (num14 == 1460109857U)
								{
									if (floorName == "OfficeFloor")
									{
										num9 = 456;
										floorMaterialType = floorMaterialType.OfficeFloor;
									}
								}
							}
							else if (floorName == "MetalPlates")
							{
								num9 = 1244;
								floorMaterialType = floorMaterialType.MetalPlates;
							}
						}
						else if (num14 <= 1596125142U)
						{
							if (num14 != 1490954098U)
							{
								if (num14 != 1539189662U)
								{
									if (num14 == 1596125142U)
									{
										if (floorName == "ElectronicPlates")
										{
											num9 = 1184;
											floorMaterialType = floorMaterialType.ElectronicPlates;
										}
									}
								}
								else if (floorName == "RedRug")
								{
									num9 = 232;
									floorMaterialType = floorMaterialType.RedRug;
								}
							}
							else if (floorName == "Normal")
							{
								if (this.gc.levelTheme == 3 || this.gc.levelTheme == 5)
								{
									num9 = 924;
								}
								else if (this.gc.levelTheme == 4)
								{
									num9 = 1184;
								}
								else
								{
									num9 = 110;
								}
								floorMaterialType = floorMaterialType.Normal;
							}
						}
						else if (num14 <= 1718579518U)
						{
							if (num14 != 1652927625U)
							{
								if (num14 == 1718579518U)
								{
									if (floorName == "GreenRug")
									{
										num9 = 212;
										floorMaterialType = floorMaterialType.GreenRug;
									}
								}
							}
							else if (floorName == "SolidPlates")
							{
								num9 = 1204;
								floorMaterialType = floorMaterialType.SolidPlates;
							}
						}
						else if (num14 != 1771158778U)
						{
							if (num14 == 1818234084U)
							{
								if (floorName == "Bathhouse")
								{
									num9 = 824;
									floorMaterialType = floorMaterialType.Bathhouse;
								}
							}
						}
						else if (floorName == "MetalFloor")
						{
							num9 = 86;
							floorMaterialType = floorMaterialType.MetalFloor;
						}
					}
					else if (num14 <= 2831163851U)
					{
						if (num14 <= 2299846656U)
						{
							if (num14 <= 2139095816U)
							{
								if (num14 != 2076307702U)
								{
									if (num14 != 2113392772U)
									{
										if (num14 == 2139095816U)
										{
											if (floorName == "PrisonFloor")
											{
												num9 = 536;
												floorMaterialType = floorMaterialType.PrisonFloor;
											}
										}
									}
									else if (floorName == "Checkerboard")
									{
										num9 = 66;
										floorMaterialType = floorMaterialType.Checkerboard;
									}
								}
								else if (floorName == "IceRink")
								{
									num9 = 984;
									array[num5, num6].ice = true;
									floorMaterialType = floorMaterialType.IceRink;
								}
							}
							else if (num14 <= 2177518981U)
							{
								if (num14 != 2166136261U)
								{
									if (num14 == 2177518981U)
									{
										if (floorName == "ConveyorBelt")
										{
											if (this.gc.levelTheme != 1 && this.gc.levelTheme != 2 && (this.gc.levelTheme != 3 || !(startingChunkReal.description == "Mall")) && (!startingChunkReal.userCreated || !(startingChunkReal.description != "Hideout")))
											{
												return;
											}
											num9 = 628;
											array[num5, num6].conveyorBelt = true;
											list.Add(array[num5, num6]);
											list2.Add(global::UnityEngine.Object.Instantiate<GameObject>(this.gc.spawnerMain.conveyorBeltImagePrefab, new Vector2((float)num5 * 0.64f, (float)num6 * 0.64f), Quaternion.Euler(0f, 0f, 0f)));
											spawner.floorLayer = 2;
											floorMaterialType = floorMaterialType.ConveyorBelt;
										}
									}
								}
								else if (floorName != null)
								{
									if (floorName.Length == 0)
									{
										num9 = 0;
										floorMaterialType = floorMaterialType.None;
									}
								}
							}
							else if (num14 != 2261389733U)
							{
								if (num14 == 2299846656U)
								{
									if (floorName == "Canal")
									{
										if (!this.gc.canalHoles)
										{
											num9 = 1004;
											array[num5, num6].water = true;
											spawner.floorLayer = 0;
											floorMaterialType = floorMaterialType.Canal;
										}
										else
										{
											num9 = 1144;
											TileData tileData = array[num5, num6];
											tileData.hole = true;
											this.tilemapFloors.SetTile(num5, num6, 0, 1);
											tileData.floorMaterialOffset = num9;
											tileData.floorMaterial = floorMaterialType.Hole;
											spawner.floorLayer = 0;
										}
									}
								}
							}
							else if (floorName == "FactoryFloor")
							{
								num9 = 476;
								floorMaterialType = floorMaterialType.FactoryFloor;
							}
						}
						else if (num14 <= 2454907322U)
						{
							if (num14 != 2350041748U)
							{
								if (num14 != 2377549183U)
								{
									if (num14 == 2454907322U)
									{
										if (floorName == "DanceFloor")
										{
											num9 = 844;
											floorMaterialType = floorMaterialType.DanceFloor;
										}
									}
								}
								else if (floorName == "HospitalFloor")
								{
									num9 = 436;
									floorMaterialType = floorMaterialType.HospitalFloor;
								}
							}
							else if (floorName == "CityParkFloor")
							{
								if (this.gc.levelTheme == 3)
								{
									num9 = 1416;
								}
								else if (this.gc.levelTheme == 5)
								{
									num9 = 1396;
								}
								else
								{
									num9 = 1044;
								}
								floorMaterialType = floorMaterialType.CityParkFloor;
							}
						}
						else if (num14 <= 2648559392U)
						{
							if (num14 != 2492018734U)
							{
								if (num14 == 2648559392U)
								{
									if (floorName == "Gym")
									{
										num9 = 864;
										floorMaterialType = floorMaterialType.Gym;
									}
								}
							}
							else if (floorName == "CaveFloor")
							{
								num9 = 736;
								floorMaterialType = floorMaterialType.CaveFloor;
							}
						}
						else if (num14 != 2722002328U)
						{
							if (num14 == 2831163851U)
							{
								if (floorName == "ArmoryFloor")
								{
									num9 = 172;
									floorMaterialType = floorMaterialType.ArmoryFloor;
								}
							}
						}
						else if (floorName == "Facility")
						{
							num9 = 1224;
							floorMaterialType = floorMaterialType.Facility;
						}
					}
					else if (num14 <= 3593819824U)
					{
						if (num14 <= 3141381387U)
						{
							if (num14 != 2891495042U)
							{
								if (num14 != 2986347453U)
								{
									if (num14 == 3141381387U)
									{
										if (floorName == "BankFloor")
										{
											if (this.gc.levelTheme == 5)
											{
												num9 = 1356;
											}
											else
											{
												num9 = 172;
											}
											floorMaterialType = floorMaterialType.BankFloor;
										}
									}
								}
								else if (floorName == "BlueRug")
								{
									num9 = 252;
									floorMaterialType = floorMaterialType.BlueRug;
								}
							}
							else if (floorName == "GreyTile")
							{
								num9 = 13;
								floorMaterialType = floorMaterialType.GreyTile;
							}
						}
						else if (num14 <= 3575277104U)
						{
							if (num14 != 3569837395U)
							{
								if (num14 == 3575277104U)
								{
									if (floorName == "Muted")
									{
										num9 = 1264;
										floorMaterialType = floorMaterialType.Muted;
									}
								}
							}
							else if (floorName == "Posh")
							{
								num9 = 904;
								floorMaterialType = floorMaterialType.Posh;
							}
						}
						else if (num14 != 3580699424U)
						{
							if (num14 == 3593819824U)
							{
								if (floorName == "Water")
								{
									num9 = 688;
									array[num5, num6].water = true;
									array[num5, num6].organic = true;
									spawner.floorLayer = 2;
									floorMaterialType = floorMaterialType.Water;
									list3.Add(new Vector2((float)num5, (float)num6));
								}
							}
						}
						else if (floorName == "Ice")
						{
							num9 = 712;
							array[num5, num6].ice = true;
							array[num5, num6].organic = true;
							spawner.floorLayer = 2;
							floorMaterialType = floorMaterialType.Ice;
						}
					}
					else if (num14 <= 3723107414U)
					{
						if (num14 != 3625141040U)
						{
							if (num14 != 3646548189U)
							{
								if (num14 == 3723107414U)
								{
									if (floorName == "DirtFloor")
									{
										num9 = 756;
										floorMaterialType = floorMaterialType.DirtFloor;
									}
								}
							}
							else if (floorName == "DarkBlueRug")
							{
								num9 = 272;
								floorMaterialType = floorMaterialType.DarkBlueRug;
							}
						}
						else if (floorName == "Bridge")
						{
							floorMaterialType = floorMaterialType.Bridge;
							array[num5, num6].bridge = true;
						}
					}
					else if (num14 <= 4173140131U)
					{
						if (num14 != 3811379713U)
						{
							if (num14 == 4173140131U)
							{
								if (floorName == "Pool")
								{
									num9 = 1024;
									array[num5, num6].water = true;
									spawner.floorLayer = 2;
									floorMaterialType = floorMaterialType.Pool;
									list3.Add(new Vector2((float)num5, (float)num6));
								}
							}
						}
						else if (floorName == "PoliceStationFloor")
						{
							num9 = 172;
							floorMaterialType = floorMaterialType.PoliceStationFloor;
						}
					}
					else if (num14 != 4198897059U)
					{
						if (num14 == 4278808183U)
						{
							if (floorName == "BathroomTile")
							{
								num9 = 46;
								floorMaterialType = floorMaterialType.BathroomTile;
							}
						}
					}
					else if (floorName == "WoodSlats")
					{
						num9 = 944;
						floorMaterialType = floorMaterialType.WoodSlats;
					}
				}
				if (floorName == "ClearFloor" || floorName == "ArenaFloor")
				{
					if (spawner.ownedByID != 55)
					{
						spawner.ownedByID = 88;
					}
					this.SetExtraFloorParams(spawner, num5, num6, floorMaterialType, array);
				}
				else if (floorName == "ClearFloor2")
				{
					this.SetExtraFloorParams(spawner, num5, num6, floorMaterialType, array);
				}
				else if (!(floorName == "Bridge"))
				{
					if (spawner.floorLayer == 0)
					{
						this.tilemapFloors.SetTile(num5, num6, 0, 1);
						array[num5, num6].floorMaterialOffset = num9;
						this.SetExtraFloorParams(spawner, num5, num6, floorMaterialType, array);
					}
					else if (spawner.floorLayer == 1)
					{
						this.tilemapFloors3.SetTile(num5, num6, 0, 1);
						array[num5, num6].floorMaterialOffset3 = num9;
						array[num5, num6].floorMaterial3 = floorMaterialType;
						if (array[num5, num6].prison == 0)
						{
							array[num5, num6].prison = spawner.prison;
						}
					}
					else if (spawner.floorLayer == 2)
					{
						this.tilemapFloors4.SetTile(num5, num6, 0, 1);
						array[num5, num6].floorMaterialOffset4 = num9;
						array[num5, num6].floorMaterial4 = floorMaterialType;
						if (array[num5, num6].prison == 0)
						{
							array[num5, num6].prison = spawner.prison;
						}
					}
				}
			}
		}
		spawner.spawned = true;
		if (floorName == "Hole" || (floorName == "Canal" && this.gc.canalHoles))
		{
			this.gc.spawnerMain.StartCoroutine(this.gc.spawnerMain.SpawnHoleLate(null, myPos, myScale, Quaternion.Euler(0f, 0f, 0f), true, false));
			return;
		}
		if (floorName == "Water" || floorName == "Canal" || floorName == "Pool")
		{
			Water water = this.gc.spawnerMain.SpawnWater(null, myPos, myScale, base.transform.rotation, true, startingChunkReal);
			for (int i = 0; i < list3.Count; i++)
			{
				this.tileInfo.tileArray[(int)list3[i].x, (int)list3[i].y].waterReal = water;
				this.tileInfo.tileArray[(int)list3[i].x, (int)list3[i].y].waterRealID = water.UID;
			}
			return;
		}
		if (!(floorName == "Ice") && !(floorName == "Bridge") && !(floorName == "CityParkFloor"))
		{
			if (floorName == "ConveyorBelt")
			{
				string direction = spawner.direction;
				string text;
				if (direction != null)
				{
					if (direction == "N")
					{
						text = "N";
						goto IL_152A;
					}
					if (direction == "S")
					{
						text = "S";
						goto IL_152A;
					}
					if (direction == "E")
					{
						text = "E";
						goto IL_152A;
					}
					if (direction == "W")
					{
						text = "W";
						goto IL_152A;
					}
				}
				text = "S";
				IL_152A:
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
				GameObject gameObject = this.gc.spawnerMain.SpawnConveyorBelt(null, myPos, myScale, base.transform.rotation, text, true, startingChunkReal).gameObject;
				ConveyorBelt component = gameObject.GetComponent<ConveyorBelt>();
				for (int j = 0; j < list.Count; j++)
				{
					list[j].direction = text;
					list2[j].transform.SetParent(gameObject.transform);
					component.imageList.Add(list2[j]);
				}
				return;
			}
			if (spawner.ownerID != 0 && spawner.ownedByID == 0)
			{
				spawner.ownedByID = spawner.ownerID;
			}
			else if (spawner.ownedByID == 0)
			{
				spawner.ownedByID = 1;
			}
			if (spawner.ownedByID != 0 && !this.gc.streamingWorld)
			{
				Vector3 vector = new Vector3(myPos.x, myPos.y, -0.7f);
				GameObject gameObject2;
				if (this.gc.streamingWorld)
				{
					if (this.gc.streamingWorldController.ownerPropertyIterator >= this.gc.streamingWorldController.ownerPropertyCount)
					{
						gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.spawnerMain.ownerPropertyColliderPrefab, vector, Quaternion.Euler(0f, 0f, 0f));
						this.gc.streamingWorldController.ownerPropertyList.Add(gameObject2);
						this.gc.streamingWorldController.ownerPropertyCount++;
					}
					this.gc.streamingWorldController.ownerPropertyList[this.gc.streamingWorldController.ownerPropertyIterator].SetActive(true);
					gameObject2 = this.gc.streamingWorldController.ownerPropertyList[this.gc.streamingWorldController.ownerPropertyIterator];
					if (gameObject2.transform.position != vector)
					{
						gameObject2.transform.position = vector;
					}
					this.gc.streamingWorldController.ownerPropertyIterator++;
				}
				else
				{
					gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.spawnerMain.ownerPropertyColliderPrefab, vector, Quaternion.Euler(0f, 0f, 0f));
				}
				BoxCollider2D component2 = gameObject2.GetComponent<BoxCollider2D>();
				if (base.transform.rotation.z > 0f)
				{
					component2.size = new Vector2(myScale.y * 0.64f, myScale.x * 0.64f);
				}
				else
				{
					component2.size = new Vector2(myScale.x * 0.64f, myScale.y * 0.64f);
				}
				gameObject2.transform.SetParent(this.gc.floorPenaltiesNest.transform);
				this.gc.ownerPropertyList.Add(gameObject2);
			}
		}
	}

	public void SetExtraFloorParams(SpawnerBasic spawner, int xPosition, int yPosition, floorMaterialType floorType, TileData[,] myTileArray)
	{
		TileData tileData = myTileArray[xPosition, yPosition];
		if (tileData.owner == 88 && spawner.ownedByID != 88)
		{
			tileData.owner = 0;
		}
		if (tileData.owner != 0 && spawner.ownedByID == 88)
		{
			return;
		}
		if (spawner.ownerID != 0 && spawner.ownedByID == 0)
		{
			spawner.ownedByID = spawner.ownerID;
		}
		else if (spawner.ownedByID == 0)
		{
			spawner.ownedByID = 1;
		}
		tileData.owner = spawner.ownedByID;
		if (tileData.prison == 0)
		{
			tileData.prison = spawner.prison;
		}
		tileData.floorMaterial = floorType;
	}
}
