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
				float num12 = num3 + 0.32f;
				while (num12 < num4)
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
					int num13;
					int num14;
					this.tilemapWalls.GetTileAtPosition(new Vector2(num11, num12), out num13, out num14);
					if (num13 > 159 || num14 > 159)
					{
						Debug.LogError(this + " (Wall) out of bounds in " + spawner.startingChunkReal);
						spawner.spawned = true;
						return;
					}
					int num15 = 0;
					int num16 = 0;
					TileData tileData = this.tileInfo.tileArray[num13, num14];
					if (wallName == null)
					{
						goto IL_08C9;
					}
					if (BasicWall.<>f__switch$map92 == null)
					{
						BasicWall.<>f__switch$map92 = new Dictionary<string, int>(10)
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
					int num17;
					if (!BasicWall.<>f__switch$map92.TryGetValue(wallName, out num17))
					{
						goto IL_08C9;
					}
					switch (num17)
					{
					case 0:
						this.tilemapWalls.SetTile(num13, num14, 0, 0);
						break;
					case 1:
						switch (this.gc.levelTheme)
						{
						case 0:
							num15 = 0;
							num16 = 0;
							break;
						case 1:
							num15 = 116;
							num16 = 259;
							break;
						case 2:
							num15 = 148;
							num16 = 329;
							break;
						case 3:
							num15 = 156;
							num16 = 399;
							break;
						case 4:
							num15 = 164;
							num16 = 469;
							break;
						case 5:
							num15 = 292;
							num16 = 1603;
							break;
						}
						this.tilemapWalls.SetTile(num13, num14, 0, num15);
						tileData.wallMaterialOffset = num15;
						tileData.wallMaterialOffsetTop = num16;
						tileData.wallMaterial = wallMaterialType.Normal;
						break;
					case 2:
						switch (this.gc.levelTheme)
						{
						case 0:
							num15 = 72;
							num16 = 140;
							break;
						case 1:
							num15 = 244;
							num16 = 1015;
							break;
						case 2:
							num15 = 220;
							num16 = 1085;
							break;
						case 3:
							num15 = 228;
							num16 = 1155;
							break;
						case 4:
							num15 = 236;
							num16 = 1225;
							break;
						case 5:
							num15 = 300;
							num16 = 1673;
							break;
						}
						if (this.gc.holeLevel && (!flag2 || (!flag3 && spawner.startingChunk == 0)))
						{
							int num18 = 192;
							tileData.hole = true;
							this.tilemapFloors.SetTile(num13, num14, 0, 1);
							tileData.floorMaterialOffset = num18;
							tileData.floorMaterial = floorMaterialType.Hole;
						}
						else
						{
							this.tilemapWalls.SetTile(num13, num14, 0, num15);
							tileData.wallMaterialOffset = num15;
							tileData.wallMaterialOffsetTop = num16;
							tileData.wallFrontVariation = true;
							if (spawner.startingChunk == 0 && this.gc.holeLevel)
							{
								this.tilemapFloors2.SetTile(num13, num14, 0, 1);
							}
						}
						tileData.wallMaterial = wallMaterialType.Border;
						break;
					case 3:
						switch (this.gc.levelTheme)
						{
						case 0:
							num15 = 36;
							num16 = 70;
							break;
						case 1:
							num15 = 130;
							num16 = 539;
							break;
						case 2:
							num15 = 172;
							num16 = 609;
							break;
						case 3:
							num15 = 180;
							num16 = 679;
							break;
						case 4:
							num15 = 188;
							num16 = 749;
							break;
						case 5:
							num15 = 276;
							num16 = 1484;
							break;
						}
						this.tilemapWalls.SetTile(num13, num14, 0, num15);
						tileData.wallMaterialOffset = num15;
						tileData.wallMaterialOffsetTop = num16;
						tileData.wallMaterial = wallMaterialType.Wood;
						break;
					case 4:
						switch (this.gc.levelTheme)
						{
						case 0:
							num15 = 108;
							num16 = 210;
							break;
						case 1:
							num15 = 138;
							num16 = 819;
							break;
						case 2:
							num15 = 196;
							num16 = 868;
							break;
						case 3:
							num15 = 204;
							num16 = 917;
							break;
						case 4:
							num15 = 212;
							num16 = 966;
							break;
						case 5:
							num15 = 284;
							num16 = 1554;
							break;
						}
						this.tilemapWalls.SetTile(num13, num14, 0, num15);
						tileData.wallMaterialOffset = num15;
						tileData.wallMaterialOffsetTop = num16;
						tileData.wallMaterial = wallMaterialType.Steel;
						break;
					case 5:
						this.tilemapWalls.SetTile(num13, num14, 0, 252);
						tileData.wallMaterialOffset = 252;
						tileData.wallMaterialOffsetTop = 1295;
						tileData.wallMaterial = wallMaterialType.Steel;
						break;
					case 6:
						this.tilemapWalls.SetTile(num13, num14, 0, 260);
						tileData.wallMaterialOffset = 260;
						tileData.wallMaterialOffsetTop = 1365;
						tileData.wallMaterial = wallMaterialType.Wood;
						break;
					case 7:
						this.tilemapWalls.SetTile(num13, num14, 0, 268);
						tileData.wallMaterialOffset = 268;
						tileData.wallMaterialOffsetTop = 1435;
						tileData.wallMaterial = wallMaterialType.Glass;
						this.gc.levelHasGlassWall = true;
						break;
					case 8:
						if (this.gc.serverPlayer)
						{
							tileData.wallMaterialOffset = 0;
							tileData.wallMaterialOffsetTop = 0;
							tileData.wallMaterial = wallMaterialType.Bars;
							tileData.barsOwner = spawner.ownedByID;
						}
						break;
					case 9:
						if (this.gc.serverPlayer)
						{
							tileData.wallMaterialOffset = 0;
							tileData.wallMaterialOffsetTop = 0;
							tileData.wallMaterial = wallMaterialType.BarbedWire;
							tileData.barsOwner = spawner.ownedByID;
						}
						break;
					case 10:
						goto IL_08C9;
					default:
						goto IL_08C9;
					}
					IL_08DF:
					num6++;
					num12 += 0.64f;
					continue;
					IL_08C9:
					this.tilemapWalls.SetTile(num13, num14, 0, 0);
					goto IL_08DF;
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
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.spawnerMain.floorPenaltyPrefab, myPos, Quaternion.Euler(base.transform.eulerAngles.x, base.transform.eulerAngles.y, base.transform.eulerAngles.z));
		gameObject.transform.localScale = myScale;
		gameObject.transform.SetParent(this.gc.floorPenaltiesNest.transform);
		this.gc.floorPenaltiesCount++;
		this.gc.floorPenaltiesList.Add(gameObject);
		Vector3 vector = new Vector3(myPos.x, myPos.y, -0.7f);
		GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.spawnerMain.holePrefab, vector, Quaternion.Euler(0f, 0f, 0f));
		Hole component = gameObject2.GetComponent<Hole>();
		BoxCollider2D component2 = gameObject2.GetComponent<BoxCollider2D>();
		if (base.transform.rotation.z > 0f)
		{
			component2.size = new Vector2(myScale.y * 0.64f - 0.64f, myScale.x * 0.64f - 0.48f);
		}
		else
		{
			component2.size = new Vector2(myScale.x * 0.64f - 0.64f, myScale.y * 0.64f - 0.48f);
		}
		gameObject2.transform.position = new Vector3(gameObject2.transform.position.x, gameObject2.transform.position.y + 0.24f, gameObject2.transform.position.z);
		BoxCollider2D component3 = gameObject2.transform.Find("HoleNoWalkZone").GetComponent<BoxCollider2D>();
		component3.size = new Vector2(gameObject2.GetComponent<BoxCollider2D>().size.x + 0.64f, gameObject2.GetComponent<BoxCollider2D>().size.y + 0.64f);
		this.gc.spawnerMain.SpawnDanger(component, "Hole", "HoleSize");
		component.transform.SetParent(this.gc.holesNest.transform);
		return component;
	}
}
