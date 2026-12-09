using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnerWall : Spawner
{
	public bool chunkN;

	public bool chunkS;

	public bool chunkE;

	public bool chunkW;

	public bool chunkNE;

	public bool chunkNW;

	public bool chunkSE;

	public bool chunkSW;

	protected override void Awake()
	{
		base.Awake();
		this.spawnerType = "Wall";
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

	public override void spawn(string wallName)
	{
		bool flag = true;
		if (this.extraVar == 1 && this.gc.percentChance(50))
		{
			flag = false;
		}
		if (flag)
		{
			Renderer component = base.transform.gameObject.GetComponent<Renderer>();
			float x = component.bounds.min.x;
			float x2 = component.bounds.max.x;
			float y = component.bounds.min.y;
			float y2 = component.bounds.max.y;
			int num = 0;
			int num2 = 0;
			float num3 = x2 - x;
			float num4 = y2 - y;
			int num5 = Mathf.RoundToInt(num3 / 0.64f);
			int num6 = Mathf.RoundToInt(num4 / 0.64f);
			bool flag2 = true;
			for (float num7 = x + 0.32f; num7 < x2; num7 += 0.64f)
			{
				float num8 = y + 0.32f;
				while (num8 < y2)
				{
					bool flag3 = false;
					if (this.gc.holeLevel && this.startingChunk == 0)
					{
						if (num == num5 - 1 && this.chunkE)
						{
							flag3 = true;
						}
						if (num == 0 && this.chunkW)
						{
							flag3 = true;
						}
						if (num2 == num6 - 1 && this.chunkN)
						{
							flag3 = true;
						}
						if (num2 == 0 && this.chunkS)
						{
							flag3 = true;
						}
						if (num == num5 - 1 && num2 == num6 - 1 && this.chunkNE)
						{
							flag3 = true;
						}
						if (num == 0 && num2 == num6 - 1 && this.chunkNW)
						{
							flag3 = true;
						}
						if (num == num5 - 1 && num2 == 0 && this.chunkSE)
						{
							flag3 = true;
						}
						if (num == 0 && num2 == 0 && this.chunkSW)
						{
							flag3 = true;
						}
					}
					else if (this.gc.holeLevel)
					{
						if (num == num5 - 1)
						{
							flag3 = true;
						}
						if (num == 0)
						{
							flag3 = true;
						}
						if (num2 == num6 - 1)
						{
							flag3 = true;
						}
						if (num2 == 0)
						{
							flag3 = true;
						}
					}
					num7 = Mathf.Round(num7 * 100f) / 100f;
					num8 = Mathf.Round(num8 * 100f) / 100f;
					int num9;
					int num10;
					this.tilemapWalls.GetTileAtPosition(new Vector2(num7, num8), out num9, out num10);
					if (num9 > 159 || num10 > 159)
					{
						Debug.LogError(this + " (Wall) out of bounds in " + base.transform.parent.GetComponent<Chunk>());
						this.spawned = true;
						base.StartCoroutine(this.WaitToDestroy());
						return;
					}
					int num11 = 0;
					int num12 = 0;
					TileData tileData = this.tileInfo.tileArray[num9, num10];
					if (wallName == null)
					{
						goto IL_08DF;
					}
					if (SpawnerWall.<>f__switch$map8F == null)
					{
						SpawnerWall.<>f__switch$map8F = new Dictionary<string, int>(10)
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
					int num13;
					if (!SpawnerWall.<>f__switch$map8F.TryGetValue(wallName, out num13))
					{
						goto IL_08DF;
					}
					switch (num13)
					{
					case 0:
						this.tilemapWalls.SetTile(num9, num10, 0, 0);
						break;
					case 1:
						switch (this.gc.levelTheme)
						{
						case 0:
							num11 = 0;
							num12 = 0;
							break;
						case 1:
							num11 = 116;
							num12 = 259;
							break;
						case 2:
							num11 = 148;
							num12 = 329;
							break;
						case 3:
							num11 = 156;
							num12 = 399;
							break;
						case 4:
							num11 = 164;
							num12 = 469;
							break;
						case 5:
							num11 = 292;
							num12 = 1603;
							break;
						}
						this.tilemapWalls.SetTile(num9, num10, 0, num11);
						tileData.wallMaterialOffset = num11;
						tileData.wallMaterialOffsetTop = num12;
						tileData.wallMaterial = wallMaterialType.Normal;
						break;
					case 2:
						switch (this.gc.levelTheme)
						{
						case 0:
							num11 = 72;
							num12 = 140;
							break;
						case 1:
							num11 = 244;
							num12 = 1015;
							break;
						case 2:
							num11 = 220;
							num12 = 1085;
							break;
						case 3:
							num11 = 228;
							num12 = 1155;
							break;
						case 4:
							num11 = 236;
							num12 = 1225;
							break;
						case 5:
							num11 = 300;
							num12 = 1673;
							break;
						}
						if (this.gc.holeLevel && (!flag2 || (!flag3 && this.startingChunk == 0)))
						{
							int num14 = 192;
							tileData.hole = true;
							this.tilemapFloors.SetTile(num9, num10, 0, 1);
							tileData.floorMaterialOffset = num14;
							tileData.floorMaterial = floorMaterialType.Hole;
						}
						else
						{
							this.tilemapWalls.SetTile(num9, num10, 0, num11);
							tileData.wallMaterialOffset = num11;
							tileData.wallMaterialOffsetTop = num12;
							tileData.wallFrontVariation = true;
							if (this.startingChunk == 0 && this.gc.holeLevel)
							{
								this.tilemapFloors2.SetTile(num9, num10, 0, 1);
							}
						}
						tileData.wallMaterial = wallMaterialType.Border;
						break;
					case 3:
						switch (this.gc.levelTheme)
						{
						case 0:
							num11 = 36;
							num12 = 70;
							break;
						case 1:
							num11 = 130;
							num12 = 539;
							break;
						case 2:
							num11 = 172;
							num12 = 609;
							break;
						case 3:
							num11 = 180;
							num12 = 679;
							break;
						case 4:
							num11 = 188;
							num12 = 749;
							break;
						case 5:
							num11 = 276;
							num12 = 1484;
							break;
						}
						this.tilemapWalls.SetTile(num9, num10, 0, num11);
						tileData.wallMaterialOffset = num11;
						tileData.wallMaterialOffsetTop = num12;
						tileData.wallMaterial = wallMaterialType.Wood;
						break;
					case 4:
						switch (this.gc.levelTheme)
						{
						case 0:
							num11 = 108;
							num12 = 210;
							break;
						case 1:
							num11 = 138;
							num12 = 819;
							break;
						case 2:
							num11 = 196;
							num12 = 868;
							break;
						case 3:
							num11 = 204;
							num12 = 917;
							break;
						case 4:
							num11 = 212;
							num12 = 966;
							break;
						case 5:
							num11 = 284;
							num12 = 1554;
							break;
						}
						this.tilemapWalls.SetTile(num9, num10, 0, num11);
						tileData.wallMaterialOffset = num11;
						tileData.wallMaterialOffsetTop = num12;
						tileData.wallMaterial = wallMaterialType.Steel;
						break;
					case 5:
						this.tilemapWalls.SetTile(num9, num10, 0, 252);
						tileData.wallMaterialOffset = 252;
						tileData.wallMaterialOffsetTop = 1295;
						tileData.wallMaterial = wallMaterialType.Steel;
						break;
					case 6:
						this.tilemapWalls.SetTile(num9, num10, 0, 260);
						tileData.wallMaterialOffset = 260;
						tileData.wallMaterialOffsetTop = 1365;
						tileData.wallMaterial = wallMaterialType.Wood;
						break;
					case 7:
						this.tilemapWalls.SetTile(num9, num10, 0, 268);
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
							tileData.barsOwner = this.ownedByID;
						}
						break;
					case 9:
						if (this.gc.serverPlayer)
						{
							tileData.wallMaterialOffset = 0;
							tileData.wallMaterialOffsetTop = 0;
							tileData.wallMaterial = wallMaterialType.BarbedWire;
							tileData.barsOwner = this.ownedByID;
						}
						break;
					case 10:
						goto IL_08DF;
					default:
						goto IL_08DF;
					}
					IL_08F5:
					num2++;
					num8 += 0.64f;
					continue;
					IL_08DF:
					this.tilemapWalls.SetTile(num9, num10, 0, 0);
					goto IL_08F5;
				}
				num++;
				num2 = 0;
			}
			this.spawned = true;
			if (this.type == "Border" && this.gc.holeLevel)
			{
				BoxCollider2D boxCollider2D = null;
				if (this.startingChunk == 0 || !flag2)
				{
					Hole hole = this.CreateHole();
					boxCollider2D = hole.GetComponent<BoxCollider2D>();
				}
				if (this.gc.holeLevel && flag2)
				{
					if (this.chunkE)
					{
						boxCollider2D.size = new Vector2(boxCollider2D.size.x - 0.64f, boxCollider2D.size.y);
						boxCollider2D.transform.position = new Vector2(boxCollider2D.transform.position.x - 0.32f, boxCollider2D.transform.position.y);
					}
					if (this.chunkW)
					{
						boxCollider2D.size = new Vector2(boxCollider2D.size.x - 0.64f, boxCollider2D.size.y);
						boxCollider2D.transform.position = new Vector2(boxCollider2D.transform.position.x + 0.32f, boxCollider2D.transform.position.y);
					}
					if (this.chunkN)
					{
						boxCollider2D.size = new Vector2(boxCollider2D.size.x, boxCollider2D.size.y - 0.64f);
						boxCollider2D.transform.position = new Vector2(boxCollider2D.transform.position.x, boxCollider2D.transform.position.y - 0.32f);
					}
					if (this.chunkS)
					{
						boxCollider2D.size = new Vector2(boxCollider2D.size.x, boxCollider2D.size.y - 0.64f);
						boxCollider2D.transform.position = new Vector2(boxCollider2D.transform.position.x, boxCollider2D.transform.position.y + 0.32f);
					}
					if (!this.chunkE && !this.chunkW && !this.chunkN && !this.chunkS)
					{
						if (this.chunkNE)
						{
							boxCollider2D.size = new Vector2(boxCollider2D.size.x, boxCollider2D.size.y - 0.64f);
							boxCollider2D.transform.position = new Vector2(boxCollider2D.transform.position.x, boxCollider2D.transform.position.y - 0.32f);
							Hole hole2 = this.CreateHole();
							hole2.GetComponent<BoxCollider2D>().size = new Vector2(boxCollider2D.size.x - 0.64f, boxCollider2D.size.y + 0.64f);
							hole2.GetComponent<BoxCollider2D>().transform.position = new Vector2(boxCollider2D.transform.position.x - 0.32f, boxCollider2D.transform.position.y + 0.32f);
						}
						if (this.chunkNW)
						{
							boxCollider2D.size = new Vector2(boxCollider2D.size.x, boxCollider2D.size.y - 0.64f);
							boxCollider2D.transform.position = new Vector2(boxCollider2D.transform.position.x, boxCollider2D.transform.position.y - 0.32f);
							Hole hole3 = this.CreateHole();
							hole3.GetComponent<BoxCollider2D>().size = new Vector2(boxCollider2D.size.x - 0.64f, boxCollider2D.size.y + 0.64f);
							hole3.GetComponent<BoxCollider2D>().transform.position = new Vector2(boxCollider2D.transform.position.x + 0.32f, boxCollider2D.transform.position.y + 0.32f);
						}
						if (this.chunkSE)
						{
							boxCollider2D.size = new Vector2(boxCollider2D.size.x, boxCollider2D.size.y - 0.64f);
							boxCollider2D.transform.position = new Vector2(boxCollider2D.transform.position.x, boxCollider2D.transform.position.y + 0.32f);
							Hole hole4 = this.CreateHole();
							hole4.GetComponent<BoxCollider2D>().size = new Vector2(boxCollider2D.size.x - 0.64f, boxCollider2D.size.y + 0.64f);
							hole4.GetComponent<BoxCollider2D>().transform.position = new Vector2(boxCollider2D.transform.position.x - 0.32f, boxCollider2D.transform.position.y - 0.32f);
						}
						if (this.chunkSW)
						{
							boxCollider2D.size = new Vector2(boxCollider2D.size.x, boxCollider2D.size.y - 0.64f);
							boxCollider2D.transform.position = new Vector2(boxCollider2D.transform.position.x, boxCollider2D.transform.position.y + 0.32f);
							Hole hole5 = this.CreateHole();
							hole5.GetComponent<BoxCollider2D>().size = new Vector2(boxCollider2D.size.x - 0.64f, boxCollider2D.size.y + 0.64f);
							hole5.GetComponent<BoxCollider2D>().transform.position = new Vector2(boxCollider2D.transform.position.x + 0.32f, boxCollider2D.transform.position.y - 0.32f);
						}
					}
				}
			}
		}
		base.StartCoroutine(this.WaitToDestroy());
	}

	public Hole CreateHole()
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.spawnerMain.floorPenaltyPrefab, base.transform.position, Quaternion.Euler(base.transform.eulerAngles.x, base.transform.eulerAngles.y, base.transform.eulerAngles.z));
		gameObject.transform.localScale = base.transform.localScale;
		gameObject.transform.SetParent(this.gc.floorPenaltiesNest.transform);
		this.gc.floorPenaltiesCount++;
		this.gc.floorPenaltiesList.Add(gameObject);
		Vector3 vector = new Vector3(base.transform.position.x, base.transform.position.y, -0.7f);
		GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.spawnerMain.holePrefab, vector, Quaternion.Euler(0f, 0f, 0f));
		Hole component = gameObject2.GetComponent<Hole>();
		BoxCollider2D component2 = gameObject2.GetComponent<BoxCollider2D>();
		if (base.transform.rotation.z > 0f)
		{
			component2.size = new Vector2(base.transform.localScale.y * 0.64f - 0.64f, base.transform.localScale.x * 0.64f - 0.48f);
		}
		else
		{
			component2.size = new Vector2(base.transform.localScale.x * 0.64f - 0.64f, base.transform.localScale.y * 0.64f - 0.48f);
		}
		gameObject2.transform.position = new Vector3(gameObject2.transform.position.x, gameObject2.transform.position.y + 0.24f, gameObject2.transform.position.z);
		BoxCollider2D component3 = gameObject2.transform.Find("HoleNoWalkZone").GetComponent<BoxCollider2D>();
		component3.size = new Vector2(gameObject2.GetComponent<BoxCollider2D>().size.x + 0.64f, gameObject2.GetComponent<BoxCollider2D>().size.y + 0.64f);
		this.gc.spawnerMain.SpawnDanger(component, "Hole", "HoleSize");
		component.transform.SetParent(this.gc.holesNest.transform);
		return component;
	}
}
