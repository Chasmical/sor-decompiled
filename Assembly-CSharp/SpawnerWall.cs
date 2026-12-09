using System;
using System.Collections;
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
						string text = ((this != null) ? this.ToString() : null);
						string text2 = " (Wall) out of bounds in ";
						Chunk component2 = base.transform.parent.GetComponent<Chunk>();
						Debug.LogError(text + text2 + ((component2 != null) ? component2.ToString() : null));
						this.spawned = true;
						base.StartCoroutine(this.WaitToDestroy());
						return;
					}
					int num11 = 0;
					int num12 = 0;
					TileData tileData = this.tileInfo.tileArray[num9, num10];
					if (wallName == null)
					{
						goto IL_0895;
					}
					uint num13 = <PrivateImplementationDetails>.ComputeStringHash(wallName);
					if (num13 <= 2166136261U)
					{
						if (num13 <= 212692823U)
						{
							if (num13 != 81868168U)
							{
								if (num13 != 212692823U)
								{
									goto IL_0895;
								}
								if (!(wallName == "Border"))
								{
									goto IL_0895;
								}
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
							}
							else
							{
								if (!(wallName == "Wood"))
								{
									goto IL_0895;
								}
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
							}
						}
						else if (num13 != 392055416U)
						{
							if (num13 != 1490954098U)
							{
								if (num13 != 2166136261U)
								{
									goto IL_0895;
								}
								if (wallName == null)
								{
									goto IL_0895;
								}
								if (wallName.Length != 0)
								{
									goto IL_0895;
								}
								this.tilemapWalls.SetTile(num9, num10, 0, 0);
							}
							else
							{
								if (!(wallName == "Normal"))
								{
									goto IL_0895;
								}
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
							}
						}
						else
						{
							if (!(wallName == "Cave"))
							{
								goto IL_0895;
							}
							this.tilemapWalls.SetTile(num9, num10, 0, 252);
							tileData.wallMaterialOffset = 252;
							tileData.wallMaterialOffsetTop = 1295;
							tileData.wallMaterial = wallMaterialType.Steel;
						}
					}
					else if (num13 <= 2545987019U)
					{
						if (num13 != 2295761426U)
						{
							if (num13 != 2545987019U)
							{
								goto IL_0895;
							}
							if (!(wallName == "Glass"))
							{
								goto IL_0895;
							}
							this.tilemapWalls.SetTile(num9, num10, 0, 268);
							tileData.wallMaterialOffset = 268;
							tileData.wallMaterialOffsetTop = 1435;
							tileData.wallMaterial = wallMaterialType.Glass;
							this.gc.levelHasGlassWall = true;
						}
						else
						{
							if (!(wallName == "Hedge"))
							{
								goto IL_0895;
							}
							this.tilemapWalls.SetTile(num9, num10, 0, 260);
							tileData.wallMaterialOffset = 260;
							tileData.wallMaterialOffsetTop = 1365;
							tileData.wallMaterial = wallMaterialType.Wood;
						}
					}
					else if (num13 != 2998535019U)
					{
						if (num13 != 3040313252U)
						{
							if (num13 != 3890724716U)
							{
								goto IL_0895;
							}
							if (!(wallName == "BarbedWire"))
							{
								goto IL_0895;
							}
							if (this.gc.serverPlayer)
							{
								tileData.wallMaterialOffset = 0;
								tileData.wallMaterialOffsetTop = 0;
								tileData.wallMaterial = wallMaterialType.BarbedWire;
								tileData.barsOwner = this.ownedByID;
							}
						}
						else
						{
							if (!(wallName == "Steel"))
							{
								goto IL_0895;
							}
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
						}
					}
					else
					{
						if (!(wallName == "Bars"))
						{
							goto IL_0895;
						}
						if (this.gc.serverPlayer)
						{
							tileData.wallMaterialOffset = 0;
							tileData.wallMaterialOffsetTop = 0;
							tileData.wallMaterial = wallMaterialType.Bars;
							tileData.barsOwner = this.ownedByID;
						}
					}
					IL_08A6:
					num2++;
					num8 += 0.64f;
					continue;
					IL_0895:
					this.tilemapWalls.SetTile(num9, num10, 0, 0);
					goto IL_08A6;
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
					boxCollider2D = this.CreateHole().GetComponent<BoxCollider2D>();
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
							Hole hole = this.CreateHole();
							hole.GetComponent<BoxCollider2D>().size = new Vector2(boxCollider2D.size.x - 0.64f, boxCollider2D.size.y + 0.64f);
							hole.GetComponent<BoxCollider2D>().transform.position = new Vector2(boxCollider2D.transform.position.x - 0.32f, boxCollider2D.transform.position.y + 0.32f);
						}
						if (this.chunkNW)
						{
							boxCollider2D.size = new Vector2(boxCollider2D.size.x, boxCollider2D.size.y - 0.64f);
							boxCollider2D.transform.position = new Vector2(boxCollider2D.transform.position.x, boxCollider2D.transform.position.y - 0.32f);
							Hole hole2 = this.CreateHole();
							hole2.GetComponent<BoxCollider2D>().size = new Vector2(boxCollider2D.size.x - 0.64f, boxCollider2D.size.y + 0.64f);
							hole2.GetComponent<BoxCollider2D>().transform.position = new Vector2(boxCollider2D.transform.position.x + 0.32f, boxCollider2D.transform.position.y + 0.32f);
						}
						if (this.chunkSE)
						{
							boxCollider2D.size = new Vector2(boxCollider2D.size.x, boxCollider2D.size.y - 0.64f);
							boxCollider2D.transform.position = new Vector2(boxCollider2D.transform.position.x, boxCollider2D.transform.position.y + 0.32f);
							Hole hole3 = this.CreateHole();
							hole3.GetComponent<BoxCollider2D>().size = new Vector2(boxCollider2D.size.x - 0.64f, boxCollider2D.size.y + 0.64f);
							hole3.GetComponent<BoxCollider2D>().transform.position = new Vector2(boxCollider2D.transform.position.x - 0.32f, boxCollider2D.transform.position.y - 0.32f);
						}
						if (this.chunkSW)
						{
							boxCollider2D.size = new Vector2(boxCollider2D.size.x, boxCollider2D.size.y - 0.64f);
							boxCollider2D.transform.position = new Vector2(boxCollider2D.transform.position.x, boxCollider2D.transform.position.y + 0.32f);
							Hole hole4 = this.CreateHole();
							hole4.GetComponent<BoxCollider2D>().size = new Vector2(boxCollider2D.size.x - 0.64f, boxCollider2D.size.y + 0.64f);
							hole4.GetComponent<BoxCollider2D>().transform.position = new Vector2(boxCollider2D.transform.position.x + 0.32f, boxCollider2D.transform.position.y - 0.32f);
						}
					}
				}
			}
		}
		base.StartCoroutine(this.WaitToDestroy());
	}

	public Hole CreateHole()
	{
		Vector3 vector = new Vector3(base.transform.position.x, base.transform.position.y, -0.7f);
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.spawnerMain.holePrefab, vector, Quaternion.Euler(0f, 0f, 0f));
		Hole component = gameObject.GetComponent<Hole>();
		BoxCollider2D component2 = gameObject.GetComponent<BoxCollider2D>();
		if (base.transform.rotation.z > 0f)
		{
			component2.size = new Vector2(base.transform.localScale.y * 0.64f - 0.64f, base.transform.localScale.x * 0.64f - 0.48f);
		}
		else
		{
			component2.size = new Vector2(base.transform.localScale.x * 0.64f - 0.64f, base.transform.localScale.y * 0.64f - 0.48f);
		}
		gameObject.transform.position = new Vector3(gameObject.transform.position.x, gameObject.transform.position.y + 0.24f, gameObject.transform.position.z);
		gameObject.transform.Find("HoleNoWalkZone").GetComponent<BoxCollider2D>().size = new Vector2(gameObject.GetComponent<BoxCollider2D>().size.x + 0.64f, gameObject.GetComponent<BoxCollider2D>().size.y + 0.64f);
		this.gc.spawnerMain.SpawnDanger(component, "Hole", "HoleSize");
		component.transform.SetParent(this.gc.holesNest.transform);
		return component;
	}
}
