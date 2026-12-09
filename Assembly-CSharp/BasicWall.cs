using System;
using System.Collections.Generic;
using UnityEngine;

public class BasicWall : MonoBehaviour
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

	public void Spawn(SpawnerBasic spawner, string wallName, Vector2 myPos, Vector2 myScale)
	{
		Chunk startingChunkReal = spawner.startingChunkReal;
		bool flag = true;
		if (spawner.extraVar == 1 && this.gc.percentChance(50))
		{
			flag = false;
		}
		if (flag)
		{
			float num = myPos.x - myScale.x / 2f * 0.64f;
			float num2 = myPos.x + myScale.x / 2f * 0.64f;
			float num3 = myPos.y - myScale.y / 2f * 0.64f;
			float num4 = myPos.y + myScale.y / 2f * 0.64f;
			int num5 = 0;
			int num6 = 0;
			float num7 = num2 - num;
			float num8 = num4 - num3;
			int num9 = Mathf.RoundToInt(num7 / 0.64f);
			int num10 = Mathf.RoundToInt(num8 / 0.64f);
			bool flag2 = true;
			for (float num11 = num + 0.32f; num11 < num2; num11 += 0.64f)
			{
				for (float num12 = num3 + 0.32f; num12 < num4; num12 += 0.64f)
				{
					bool flag3 = false;
					if (this.gc.holeLevel && spawner.startingChunk == 0)
					{
						if (num5 == num9 - 1 && spawner.chunkE)
						{
							flag3 = true;
						}
						if (num5 == 0 && spawner.chunkW)
						{
							flag3 = true;
						}
						if (num6 == num10 - 1 && spawner.chunkN)
						{
							flag3 = true;
						}
						if (num6 == 0 && spawner.chunkS)
						{
							flag3 = true;
						}
						if (num5 == num9 - 1 && num6 == num10 - 1 && spawner.chunkNE)
						{
							flag3 = true;
						}
						if (num5 == 0 && num6 == num10 - 1 && spawner.chunkNW)
						{
							flag3 = true;
						}
						if (num5 == num9 - 1 && num6 == 0 && spawner.chunkSE)
						{
							flag3 = true;
						}
						if (num5 == 0 && num6 == 0 && spawner.chunkSW)
						{
							flag3 = true;
						}
					}
					else if (this.gc.holeLevel)
					{
						if (num5 == num9 - 1)
						{
							flag3 = true;
						}
						if (num5 == 0)
						{
							flag3 = true;
						}
						if (num6 == num10 - 1)
						{
							flag3 = true;
						}
						if (num6 == 0)
						{
							flag3 = true;
						}
					}
					num11 = Mathf.Round(num11 * 100f) / 100f;
					num12 = Mathf.Round(num12 * 100f) / 100f;
					TileData[,] array = this.gc.tileInfo.tileArray;
					bool flag4 = true;
					if (this.gc.streamingWorld)
					{
						float num13 = num11 - 0.64f;
						float num14 = num12 - 0.64f;
						int num15 = (int)((num13 + 0.32f) / 0.64f);
						int num16 = (int)((num14 + 0.32f) / 0.64f);
						this.gc.tileInfo.GetTileArray(num15, num16);
						StreamingTileArray curStreamingTileArray = this.gc.tileInfo.curStreamingTileArray;
						this.tilemapWalls = curStreamingTileArray.streamingTileMaps.tilemapWalls;
						array = curStreamingTileArray.tileArray;
						this.gc.tileInfo.curStreamingTileArray = null;
						TileData tileData = this.gc.tileInfo.GetTileData(new Vector2(num13, num14));
						WorldDataWall chunkWorldDataWall = this.gc.saveLoadStreaming.GetChunkWorldDataWall((int)curStreamingTileArray.worldChunkPos.x, (int)curStreamingTileArray.worldChunkPos.y);
						if (chunkWorldDataWall != null)
						{
							int objectElementInWorldDataWall = this.gc.saveLoadStreaming.GetObjectElementInWorldDataWall(chunkWorldDataWall, tileData.posX, tileData.posY);
							if (objectElementInWorldDataWall != -99 && chunkWorldDataWall.destroyedList[objectElementInWorldDataWall])
							{
								flag4 = false;
								int num17;
								int num18;
								this.tilemapWalls.GetTileAtPosition(new Vector2(num11, num12), out num17, out num18);
								num17--;
								num18--;
								TileData tileData2 = array[num17, num18];
								tileData2.wallMaterialOriginal = wallMaterialType.Normal;
							}
						}
					}
					if (flag4)
					{
						int num17;
						int num18;
						this.tilemapWalls.GetTileAtPosition(new Vector2(num11, num12), out num17, out num18);
						if (this.gc.streamingWorld)
						{
							num17--;
							num18--;
						}
						if (num17 > 159 || num18 > 159)
						{
							Debug.LogError(this + " (Wall) out of bounds in " + spawner.startingChunkReal);
							spawner.spawned = true;
							return;
						}
						int num19 = 0;
						int num20 = 0;
						TileData tileData3 = array[num17, num18];
						if (wallName == null)
						{
							goto IL_0A8B;
						}
						if (BasicWall.<>f__switch$mapC0 == null)
						{
							BasicWall.<>f__switch$mapC0 = new Dictionary<string, int>(10)
							{
								{
									string.Empty,
									0
								},
								{ "Normal", 1 },
								{ "Border", 2 },
								{ "Wood", 3 },
								{ "Steel", 4 },
								{ "Cave", 5 },
								{ "Hedge", 6 },
								{ "Glass", 7 },
								{ "Bars", 8 },
								{ "BarbedWire", 9 }
							};
						}
						int num21;
						if (!BasicWall.<>f__switch$mapC0.TryGetValue(wallName, out num21))
						{
							goto IL_0A8B;
						}
						switch (num21)
						{
						case 0:
							this.tilemapWalls.SetTile(num17, num18, 0, 0);
							break;
						case 1:
							switch (this.gc.levelTheme)
							{
							case 0:
								num19 = 0;
								num20 = 0;
								break;
							case 1:
								num19 = 116;
								num20 = 259;
								break;
							case 2:
								num19 = 148;
								num20 = 329;
								break;
							case 3:
								num19 = 156;
								num20 = 399;
								break;
							case 4:
								num19 = 164;
								num20 = 469;
								break;
							case 5:
								num19 = 292;
								num20 = 1603;
								break;
							}
							this.tilemapWalls.SetTile(num17, num18, 0, num19);
							tileData3.wallMaterialOffset = num19;
							tileData3.wallMaterialOffsetTop = num20;
							tileData3.wallMaterial = wallMaterialType.Normal;
							break;
						case 2:
							switch (this.gc.levelTheme)
							{
							case 0:
								num19 = 72;
								num20 = 140;
								break;
							case 1:
								num19 = 244;
								num20 = 1015;
								break;
							case 2:
								num19 = 220;
								num20 = 1085;
								break;
							case 3:
								num19 = 228;
								num20 = 1155;
								break;
							case 4:
								num19 = 236;
								num20 = 1225;
								break;
							case 5:
								num19 = 300;
								num20 = 1673;
								break;
							}
							if (this.gc.holeLevel && (!flag2 || (!flag3 && spawner.startingChunk == 0)))
							{
								int num22 = 192;
								tileData3.hole = true;
								this.tilemapFloors.SetTile(num17, num18, 0, 1);
								tileData3.floorMaterialOffset = num22;
								tileData3.floorMaterial = floorMaterialType.Hole;
							}
							else
							{
								this.tilemapWalls.SetTile(num17, num18, 0, num19);
								tileData3.wallMaterialOffset = num19;
								tileData3.wallMaterialOffsetTop = num20;
								tileData3.wallFrontVariation = true;
								if (spawner.startingChunk == 0 && this.gc.holeLevel)
								{
									this.tilemapFloors2.SetTile(num17, num18, 0, 1);
								}
							}
							tileData3.wallMaterial = wallMaterialType.Border;
							break;
						case 3:
							switch (this.gc.levelTheme)
							{
							case 0:
								num19 = 36;
								num20 = 70;
								break;
							case 1:
								num19 = 130;
								num20 = 539;
								break;
							case 2:
								num19 = 172;
								num20 = 609;
								break;
							case 3:
								num19 = 180;
								num20 = 679;
								break;
							case 4:
								num19 = 188;
								num20 = 749;
								break;
							case 5:
								num19 = 276;
								num20 = 1484;
								break;
							}
							this.tilemapWalls.SetTile(num17, num18, 0, num19);
							tileData3.wallMaterialOffset = num19;
							tileData3.wallMaterialOffsetTop = num20;
							tileData3.wallMaterial = wallMaterialType.Wood;
							break;
						case 4:
							switch (this.gc.levelTheme)
							{
							case 0:
								num19 = 108;
								num20 = 210;
								break;
							case 1:
								num19 = 138;
								num20 = 819;
								break;
							case 2:
								num19 = 196;
								num20 = 868;
								break;
							case 3:
								num19 = 204;
								num20 = 917;
								break;
							case 4:
								num19 = 212;
								num20 = 966;
								break;
							case 5:
								num19 = 284;
								num20 = 1554;
								break;
							}
							this.tilemapWalls.SetTile(num17, num18, 0, num19);
							tileData3.wallMaterialOffset = num19;
							tileData3.wallMaterialOffsetTop = num20;
							tileData3.wallMaterial = wallMaterialType.Steel;
							break;
						case 5:
							this.tilemapWalls.SetTile(num17, num18, 0, 252);
							tileData3.wallMaterialOffset = 252;
							tileData3.wallMaterialOffsetTop = 1295;
							tileData3.wallMaterial = wallMaterialType.Steel;
							break;
						case 6:
							this.tilemapWalls.SetTile(num17, num18, 0, 260);
							tileData3.wallMaterialOffset = 260;
							tileData3.wallMaterialOffsetTop = 1365;
							tileData3.wallMaterial = wallMaterialType.Wood;
							break;
						case 7:
							this.tilemapWalls.SetTile(num17, num18, 0, 268);
							tileData3.wallMaterialOffset = 268;
							tileData3.wallMaterialOffsetTop = 1435;
							tileData3.wallMaterial = wallMaterialType.Glass;
							this.gc.levelHasGlassWall = true;
							break;
						case 8:
							if (this.gc.serverPlayer || this.gc.streamingWorld)
							{
								tileData3.wallMaterialOffset = 0;
								tileData3.wallMaterialOffsetTop = 0;
								tileData3.wallMaterial = wallMaterialType.Bars;
								tileData3.barsOwner = spawner.ownedByID;
							}
							break;
						case 9:
							if (this.gc.serverPlayer || this.gc.streamingWorld)
							{
								tileData3.wallMaterialOffset = 0;
								tileData3.wallMaterialOffsetTop = 0;
								tileData3.wallMaterial = wallMaterialType.BarbedWire;
								tileData3.barsOwner = spawner.ownedByID;
							}
							break;
						case 10:
							goto IL_0A8B;
						default:
							goto IL_0A8B;
						}
						IL_0AA1:
						tileData3.wallMaterialOriginal = tileData3.wallMaterial;
						goto IL_0AAF;
						IL_0A8B:
						this.tilemapWalls.SetTile(num17, num18, 0, 0);
						goto IL_0AA1;
					}
					IL_0AAF:
					num6++;
				}
				num5++;
				num6 = 0;
			}
			spawner.spawned = true;
			if (spawner.type == "Border" && this.gc.holeLevel)
			{
				BoxCollider2D boxCollider2D = null;
				if (spawner.startingChunk == 0 || !flag2)
				{
					Hole hole = this.CreateHole(spawner, myPos, myScale);
					boxCollider2D = hole.GetComponent<BoxCollider2D>();
				}
				if (this.gc.holeLevel && flag2)
				{
					if (spawner.chunkE)
					{
						boxCollider2D.size = new Vector2(boxCollider2D.size.x - 0.64f, boxCollider2D.size.y);
						boxCollider2D.transform.position = new Vector2(boxCollider2D.transform.position.x - 0.32f, boxCollider2D.transform.position.y);
					}
					if (spawner.chunkW)
					{
						boxCollider2D.size = new Vector2(boxCollider2D.size.x - 0.64f, boxCollider2D.size.y);
						boxCollider2D.transform.position = new Vector2(boxCollider2D.transform.position.x + 0.32f, boxCollider2D.transform.position.y);
					}
					if (spawner.chunkN)
					{
						boxCollider2D.size = new Vector2(boxCollider2D.size.x, boxCollider2D.size.y - 0.64f);
						boxCollider2D.transform.position = new Vector2(boxCollider2D.transform.position.x, boxCollider2D.transform.position.y - 0.32f);
					}
					if (spawner.chunkS)
					{
						boxCollider2D.size = new Vector2(boxCollider2D.size.x, boxCollider2D.size.y - 0.64f);
						boxCollider2D.transform.position = new Vector2(boxCollider2D.transform.position.x, boxCollider2D.transform.position.y + 0.32f);
					}
					if (!spawner.chunkE && !spawner.chunkW && !spawner.chunkN && !spawner.chunkS)
					{
						if (spawner.chunkNE)
						{
							boxCollider2D.size = new Vector2(boxCollider2D.size.x, boxCollider2D.size.y - 0.64f);
							boxCollider2D.transform.position = new Vector2(boxCollider2D.transform.position.x, boxCollider2D.transform.position.y - 0.32f);
							Hole hole2 = this.CreateHole(spawner, myPos, myScale);
							hole2.GetComponent<BoxCollider2D>().size = new Vector2(boxCollider2D.size.x - 0.64f, boxCollider2D.size.y + 0.64f);
							hole2.GetComponent<BoxCollider2D>().transform.position = new Vector2(boxCollider2D.transform.position.x - 0.32f, boxCollider2D.transform.position.y + 0.32f);
						}
						if (spawner.chunkNW)
						{
							boxCollider2D.size = new Vector2(boxCollider2D.size.x, boxCollider2D.size.y - 0.64f);
							boxCollider2D.transform.position = new Vector2(boxCollider2D.transform.position.x, boxCollider2D.transform.position.y - 0.32f);
							Hole hole3 = this.CreateHole(spawner, myPos, myScale);
							hole3.GetComponent<BoxCollider2D>().size = new Vector2(boxCollider2D.size.x - 0.64f, boxCollider2D.size.y + 0.64f);
							hole3.GetComponent<BoxCollider2D>().transform.position = new Vector2(boxCollider2D.transform.position.x + 0.32f, boxCollider2D.transform.position.y + 0.32f);
						}
						if (spawner.chunkSE)
						{
							boxCollider2D.size = new Vector2(boxCollider2D.size.x, boxCollider2D.size.y - 0.64f);
							boxCollider2D.transform.position = new Vector2(boxCollider2D.transform.position.x, boxCollider2D.transform.position.y + 0.32f);
							Hole hole4 = this.CreateHole(spawner, myPos, myScale);
							hole4.GetComponent<BoxCollider2D>().size = new Vector2(boxCollider2D.size.x - 0.64f, boxCollider2D.size.y + 0.64f);
							hole4.GetComponent<BoxCollider2D>().transform.position = new Vector2(boxCollider2D.transform.position.x - 0.32f, boxCollider2D.transform.position.y - 0.32f);
						}
						if (spawner.chunkSW)
						{
							boxCollider2D.size = new Vector2(boxCollider2D.size.x, boxCollider2D.size.y - 0.64f);
							boxCollider2D.transform.position = new Vector2(boxCollider2D.transform.position.x, boxCollider2D.transform.position.y + 0.32f);
							Hole hole5 = this.CreateHole(spawner, myPos, myScale);
							hole5.GetComponent<BoxCollider2D>().size = new Vector2(boxCollider2D.size.x - 0.64f, boxCollider2D.size.y + 0.64f);
							hole5.GetComponent<BoxCollider2D>().transform.position = new Vector2(boxCollider2D.transform.position.x + 0.32f, boxCollider2D.transform.position.y - 0.32f);
						}
					}
				}
			}
		}
	}

	public Hole CreateHole(SpawnerBasic spawner, Vector2 myPos, Vector2 myScale)
	{
		Vector3 vector = new Vector3(myPos.x, myPos.y, -0.7f);
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.spawnerMain.holePrefab, vector, Quaternion.Euler(0f, 0f, 0f));
		Hole component = gameObject.GetComponent<Hole>();
		BoxCollider2D component2 = gameObject.GetComponent<BoxCollider2D>();
		if (base.transform.rotation.z > 0f)
		{
			component2.size = new Vector2(myScale.y * 0.64f - 0.64f, myScale.x * 0.64f - 0.48f);
		}
		else
		{
			component2.size = new Vector2(myScale.x * 0.64f - 0.64f, myScale.y * 0.64f - 0.48f);
		}
		gameObject.transform.position = new Vector3(gameObject.transform.position.x, gameObject.transform.position.y + 0.24f, gameObject.transform.position.z);
		BoxCollider2D component3 = gameObject.transform.Find("HoleNoWalkZone").GetComponent<BoxCollider2D>();
		component3.size = new Vector2(gameObject.GetComponent<BoxCollider2D>().size.x + 0.64f, gameObject.GetComponent<BoxCollider2D>().size.y + 0.64f);
		this.gc.spawnerMain.SpawnDanger(component, "Hole", "HoleSize");
		component.transform.SetParent(this.gc.holesNest.transform);
		return component;
	}
}
