using System;
using UnityEngine;
using UnityEngine.Networking;

public class SpawnerObject : Spawner
{
	public string direction;

	protected override void Awake()
	{
		base.Awake();
		this.spawnerType = "Object";
		if (!this.gc.serverPlayer && !this.gc.clientControlling)
		{
			this.spawned = true;
			this.gc.loadLevel.spawners.Remove(base.gameObject);
			global::UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	public override void spawn(string objectRealName)
	{
		if (this.gc.tileInfo.GetTileData(base.transform.position).tracks)
		{
			this.spawned = true;
			global::UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		Chunk chunk = base.transform.parent.GetComponent<Chunk>();
		if (chunk == null)
		{
			chunk = base.transform.parent.transform.parent.GetComponent<Chunk>();
		}
		if (this.gc.levelTheme == 1 && objectRealName == "Generator" && (chunk.description == "Hideout" || chunk.description == "Factory"))
		{
			bool flag = true;
			foreach (ObjectReal objectReal in this.gc.objectRealList)
			{
				if (objectReal.objectName == "Generator2")
				{
					flag = false;
				}
			}
			if (flag)
			{
				objectRealName = "Generator2";
			}
		}
		bool flag2 = false;
		if (objectRealName == "SwitchBasic")
		{
			if (this.gc.levelTheme == 2 && (chunk.description == "Hideout" || chunk.description == "Factory"))
			{
				objectRealName = "SlimeBarrel";
				flag2 = true;
			}
			else if (this.gc.levelTheme == 3 && (chunk.description == "Hideout" || chunk.description == "Factory"))
			{
				objectRealName = "ExplodingBarrel";
				flag2 = true;
			}
		}
		int num = 0;
		for (int i = 0; i < this.gc.objectRealList.Count; i++)
		{
			ObjectReal objectReal2 = this.gc.objectRealList[i];
			if (objectReal2.objectName == objectRealName)
			{
				num++;
			}
		}
		this.objectRealPrefab = this.gr.objectPrefabDic[objectRealName];
		if (num < this.objectRealPrefab.GetComponent<ObjectReal>().maxCount)
		{
			Vector3 vector = new Vector3(base.transform.position.x, base.transform.position.y, -0.7f);
			GameObject gameObject = null;
			if (this.gc.objectPools)
			{
				gameObject = this.gc.poolsScene.SpawnObjectReal(objectRealName, this.objectRealPrefab, vector);
			}
			else
			{
				gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.objectRealPrefab, vector, Quaternion.Euler(0f, 0f, 0f));
			}
			ObjectReal component = gameObject.GetComponent<ObjectReal>();
			gameObject.name = string.Concat(new object[] { objectRealName, " (", component.UID, ")" });
			component.NetworkobjectName = objectRealName;
			component.scenarioChoice = this.scenarioChoice;
			component.wasSwitch = flag2;
			string text = "Yes";
			if (component.dontSpawn)
			{
				text = "No";
			}
			if (component.spawnChanceSpecial)
			{
				int num2 = this.gc.FindScenarioDifficulty(component);
				text = this.rnd.RandomSelect(component.objectName + "SpawnChance" + num2, "Others");
			}
			if (component.destroyIfBetweenWalls)
			{
				int num3 = 0;
				int num4 = 0;
				this.gc.tileInfo.tilemapWalls.GetTileAtPosition(new Vector2(component.transform.position.x, component.transform.position.y), out num3, out num4);
				if (num3 > 157 || num4 > 157)
				{
					Debug.LogError(component + " out of bounds in " + chunk);
					this.spawned = true;
					global::UnityEngine.Object.Destroy(base.gameObject);
					component.DestroyMe();
					return;
				}
				if (this.gc.tileInfo.DestroyIfBetweenWalls(component.transform.position))
				{
					text = "No";
				}
			}
			if (text == "No")
			{
				this.gc.playfieldObjectDic.Remove(component.UID);
				this.gc.objectRealList.Remove(component);
				this.gc.objectRealListActive.Remove(component);
				this.gc.objectRealListAnimator.Remove(component);
				this.gc.objectRealListAnimatedSprite.Remove(component);
				this.gc.objectRealListUpdate.Remove(component);
				this.gc.objectRealListWithDestroyed.Remove(component);
				this.gc.quests.RemoveObjectFromQuestLists(component);
				component.graphUpdateScene.Apply();
				if (this.gc.objectPools)
				{
					if (this.gc.poolsScene.CanPoolObject(objectRealName))
					{
						gameObject.SetActive(false);
					}
					else
					{
						global::UnityEngine.Object.Destroy(gameObject);
					}
				}
				else
				{
					global::UnityEngine.Object.Destroy(gameObject);
				}
			}
			else if (text == "Yes")
			{
				if (this.ownerID != 0 && this.ownedByID == 0)
				{
					component.Networkowner = this.ownerID;
				}
				else
				{
					component.Networkowner = this.ownedByID;
				}
				if (this.gc.levelShape == 2)
				{
					component.Networkowner = 1;
				}
				component.NetworkstartingChunk = this.startingChunk;
				component.startingChunkReal = chunk;
				if (chunk != null)
				{
					component.hasStartingChunkReal = true;
				}
				component.NetworkstartingChunkRealDescription = chunk.description;
				component.NetworkstartingSector = chunk.sector;
				component.chunkFunctionType = chunk.functionType;
				component.NetworkstartingPosition = base.transform.position;
				component.transform.SetParent(this.gc.objectRealsNest.transform);
				component.extraVar = this.extraVar;
				component.important = this.important;
				if (!component.movingObject)
				{
					component.gameObject.isStatic = true;
				}
				component.AdjustZ();
				string text2 = "N";
				if (this.direction == string.Empty && (component.objectName == "Door" || component.objectName == "Window"))
				{
					Debug.LogError(string.Concat(new object[] { "Direction Missing for ", component, " in ", chunk }));
				}
				else if (this.direction == string.Empty && component.faceAwayFromWalls)
				{
					this.skipRotations = true;
					int num5;
					int num6;
					this.tilemapWalls.GetTileAtPosition(new Vector2(base.transform.position.x, base.transform.position.y), out num5, out num6);
					if (this.tileInfo.tileArray[num5, num6 + 1].wallMaterial != wallMaterialType.None)
					{
						this.direction = "S";
					}
					else if (this.tileInfo.tileArray[num5, num6 - 1].wallMaterial != wallMaterialType.None)
					{
						this.direction = "N";
					}
					else if (this.tileInfo.tileArray[num5 - 1, num6].wallMaterial != wallMaterialType.None)
					{
						this.direction = "E";
					}
					else if (this.tileInfo.tileArray[num5 + 1, num6].wallMaterial != wallMaterialType.None)
					{
						this.direction = "W";
					}
				}
				else if (this.direction == string.Empty && component.faceAwayFromWallsFlipEW)
				{
					this.skipRotations = true;
					int num7;
					int num8;
					this.tilemapWalls.GetTileAtPosition(new Vector2(base.transform.position.x, base.transform.position.y), out num7, out num8);
					if (this.tileInfo.tileArray[num7 - 1, num8].wallMaterial != wallMaterialType.None)
					{
						this.direction = "E";
					}
					else if (this.tileInfo.tileArray[num7 + 1, num8].wallMaterial != wallMaterialType.None)
					{
						this.direction = "W";
						component.transform.localScale = new Vector3(-component.transform.localScale.x, component.transform.localScale.y, component.transform.localScale.z);
					}
					else if (global::UnityEngine.Random.Range(0, 2) == 0)
					{
						this.direction = "E";
					}
					else
					{
						this.direction = "W";
						component.transform.localScale = new Vector3(-component.transform.localScale.x, component.transform.localScale.y, component.transform.localScale.z);
					}
				}
				else if (this.direction == string.Empty)
				{
					this.skipRotations = true;
				}
				string text3 = this.direction;
				if (text3 != null)
				{
					if (text3 == "N")
					{
						text2 = "N";
						goto IL_0A64;
					}
					if (text3 == "S")
					{
						text2 = "S";
						goto IL_0A64;
					}
					if (text3 == "E")
					{
						text2 = "E";
						goto IL_0A64;
					}
					if (text3 == "W")
					{
						text2 = "W";
						goto IL_0A64;
					}
				}
				text2 = "S";
				IL_0A64:
				if (chunk.chunkDirX == "Reverse" && !this.skipRotations && text2 != null)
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
				if (chunk.chunkDirY == "Reverse" && !this.skipRotations && text2 != null)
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
				if (chunk.chunkRotate == 1 && !this.skipRotations && text2 != null)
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
				if (this.direction != string.Empty && !this.skipRotations && !component.fourDirection && text2 == "W")
				{
					component.transform.localScale = new Vector3(-component.transform.localScale.x, component.transform.localScale.y, component.transform.localScale.z);
				}
				BoxCollider2D boxCollider2D = component.GetComponent<BoxCollider2D>();
				try
				{
					if (boxCollider2D == null)
					{
						boxCollider2D = component.transform.Find("ObjectColliderChild").GetComponent<BoxCollider2D>();
					}
				}
				catch
				{
				}
				try
				{
					BoxCollider2D component2 = component.transform.GetChild(0).GetComponent<BoxCollider2D>();
					string colliderSize = component.colliderSize;
					if (colliderSize != null)
					{
						if (colliderSize == "Wide")
						{
							if (boxCollider2D != null)
							{
								boxCollider2D.size = new Vector2(0.64f, 0.24f);
								boxCollider2D.offset = new Vector2(0f, 0.04f);
							}
							component2.size = new Vector2(0.56f, 0.64f);
							component2.offset = new Vector2(0f, 0f);
							goto IL_0F9D;
						}
						if (colliderSize == "Long")
						{
							if (boxCollider2D != null)
							{
								boxCollider2D.size = new Vector2(0.4f, 0.28f);
								boxCollider2D.offset = new Vector2(0f, -0.18f);
							}
							component2.size = new Vector2(0.56f, 1f);
							component2.offset = new Vector2(0f, -0.08f);
							goto IL_0F9D;
						}
						if (colliderSize == "Huge")
						{
							if (boxCollider2D != null)
							{
								boxCollider2D.size = new Vector2(1.04f, 0.68f);
								boxCollider2D.offset = new Vector2(0f, 0.02f);
							}
							component2.size = new Vector2(1.12f, 1.12f);
							component2.offset = new Vector2(0f, 0f);
							Vector3 vector2 = new Vector3(component.transform.position.x, component.transform.position.y, -2f + (component.transform.position.y + 0.4f) * 100f / 100000f);
							component.transform.position = vector2;
							component.transform.GetChild(0).transform.localPosition = new Vector3(0f, 0f, -1E-06f);
							goto IL_0F9D;
						}
					}
					if (boxCollider2D != null)
					{
						boxCollider2D.size = new Vector2(0.4f, 0.28f);
						boxCollider2D.offset = new Vector2(0f, 0.06f);
					}
					component2.size = new Vector2(0.56f, 0.56f);
					component2.offset = new Vector2(0f, 0f);
					IL_0F9D:;
				}
				catch
				{
				}
				if (component.attachedToWall)
				{
					TileData tileData = this.gc.tileInfo.GetTileData(component.tr.position);
					this.gc.tileInfo.tileArray[tileData.posX, tileData.posY].isNearAttachedObject = true;
					if (text2 == "W")
					{
						this.gc.tileInfo.tileArray[tileData.posX + 1, tileData.posY].isNearAttachedObject = true;
					}
					else if (text2 == "E")
					{
						this.gc.tileInfo.tileArray[tileData.posX - 1, tileData.posY].isNearAttachedObject = true;
					}
					else if (text2 == "S")
					{
						this.gc.tileInfo.tileArray[tileData.posX, tileData.posY + 1].isNearAttachedObject = true;
					}
					else if (text2 == "N")
					{
						this.gc.tileInfo.tileArray[tileData.posX, tileData.posY - 1].isNearAttachedObject = true;
					}
				}
				if (component.shiftTowardWalls)
				{
					component.ShiftTowardWalls();
				}
				else if (component.shiftTowardWallsExclusive)
				{
					component.ShiftTowardWallsExclusive(text2);
				}
				else if (component.objectName != "Door" && component.objectName != "Window" && component.objectName != "DoorHelper" && component.objectName != "DoorHelper2" && component.objectName != "WindowHelper" && component.objectName != "Counter" && component.objectName != "Bars")
				{
					component.shiftAmountS = -0.16f;
					int num9;
					int num10;
					this.tilemapWalls.GetTileAtPosition(new Vector2(base.transform.position.x, base.transform.position.y), out num9, out num10);
					if (this.tileInfo.tileArray[num9, num10 - 1].wallMaterial != wallMaterialType.None)
					{
						component.transform.position = new Vector3(component.transform.position.x, component.transform.position.y - component.shiftAmountS, component.transform.position.z);
					}
				}
				if (component.fourDirection)
				{
					BoxCollider2D component3 = component.transform.GetChild(0).GetComponent<BoxCollider2D>();
					if (text2 == "E")
					{
						component.ChangeSprite(component.objectName + "E");
						component.NetworkstartingObjectSprite = component.objectName + "E";
						if (boxCollider2D != null)
						{
							boxCollider2D.size = new Vector2(0.32f, 0.28f);
							boxCollider2D.offset = new Vector2(-0f, 0.06f);
						}
						component3.size = new Vector2(0.4f, 0.56f);
						component3.offset = new Vector2(0f, 0f);
					}
					else if (text2 == "W")
					{
						component.ChangeSprite(component.objectName + "W");
						component.NetworkstartingObjectSprite = component.objectName + "W";
						if (boxCollider2D != null)
						{
							boxCollider2D.size = new Vector2(0.32f, 0.28f);
							boxCollider2D.offset = new Vector2(0f, 0.06f);
						}
						component3.size = new Vector2(0.4f, 0.56f);
						component3.offset = new Vector2(0f, 0f);
					}
					else if (text2 == "N")
					{
						component.ChangeSprite(component.objectName + "N");
						component.NetworkstartingObjectSprite = component.objectName + "N";
					}
					else if (text2 == "S")
					{
						component.ChangeSprite(component.objectName);
						component.NetworkstartingObjectSprite = component.objectName;
					}
				}
				Vector3 zero = Vector3.zero;
				Vector3 zero2 = Vector3.zero;
				if ((component.objectName == "Door" || component.objectName == "Window") && text2 != null)
				{
					if (!(text2 == "N"))
					{
						if (!(text2 == "S"))
						{
							if (!(text2 == "E"))
							{
								if (text2 == "W")
								{
									zero = new Vector3(base.transform.position.x - 0.64f, base.transform.position.y, component.transform.position.z);
									zero2 = new Vector3(base.transform.position.x - 0.14f, base.transform.position.y, component.transform.position.z);
								}
							}
							else
							{
								zero = new Vector3(base.transform.position.x + 0.64f, base.transform.position.y, component.transform.position.z);
								zero2 = new Vector3(base.transform.position.x + 0.14f, base.transform.position.y, component.transform.position.z);
							}
						}
						else
						{
							zero = new Vector3(base.transform.position.x, base.transform.position.y - 0.64f, component.transform.position.z);
							zero2 = new Vector3(base.transform.position.x, base.transform.position.y, component.transform.position.z);
						}
					}
					else
					{
						zero = new Vector3(base.transform.position.x, base.transform.position.y + 0.64f, component.transform.position.z);
						zero2 = new Vector3(base.transform.position.x, base.transform.position.y + 0.26f, component.transform.position.z);
					}
				}
				component.Networkdirection = text2;
				if (component.objectName == "Door")
				{
					DoorHelper component4 = component.transform.Find("DoorHelper").GetComponent<DoorHelper>();
					component4.transform.position = zero;
					component4.name = "DoorHelper (" + component.UID + ")";
					component4.NetworkobjectName = "DoorHelper";
					component4.Networkowner = this.ownedByID;
					component4.NetworkstartingChunk = this.startingChunk;
					component4.NetworkstartingPosition = base.transform.position;
					component4.transform.SetParent(component.transform);
					DoorHelper2 component5 = component.transform.Find("DoorHelper2").GetComponent<DoorHelper2>();
					component5.transform.position = zero2;
					component5.name = "DoorHelper2 (" + component.UID + ")";
					component5.NetworkobjectName = "DoorHelper2";
					component5.Networkowner = this.ownedByID;
					component5.NetworkstartingChunk = this.startingChunk;
					component5.NetworkstartingPosition = base.transform.position;
					component5.transform.SetParent(component.transform);
					Door door = (Door)component;
					door.doorHelper = component4;
					component4.door = door;
					door.doorHelper2 = component5;
					component5.door = door;
					door.Networkdirection = text2;
					if (text2 == "N" || text2 == "S")
					{
						boxCollider2D.size = new Vector2(0.64f, 0.4f);
						boxCollider2D.offset = new Vector2(0f, 0.12f);
						door.spr.transform.position = new Vector3(door.spr.transform.position.x, door.spr.transform.position.y + 0.12f, door.spr.transform.position.z);
					}
					else if (text2 == "W" || text2 == "E")
					{
						boxCollider2D.size = new Vector2(0.24f, 0.84f);
						boxCollider2D.offset = new Vector2(0f, -0.1f);
						component.transform.position = new Vector3(component.transform.position.x, component.transform.position.y + 0.28f, component.transform.position.z);
						door.ChangeSprite("DoorNS");
					}
					if (this.extraVar == 1 && (this.gc.serverPlayer || this.gc.clientControlling))
					{
						door.Lock();
						door.NetworkdoMakeHard = true;
					}
					else if (this.extraVar == 7 && (this.gc.serverPlayer || this.gc.clientControlling))
					{
						door.Lock();
						door.NetworkdoMakeHard = true;
					}
					else if (this.extraVar == 8 && (this.gc.serverPlayer || this.gc.clientControlling))
					{
						door.Lock();
						door.NetworkdoMakeHard = false;
					}
					if (this.extraVar == 2 && (this.gc.serverPlayer || this.gc.clientControlling))
					{
						string text4 = string.Empty;
						if (door.direction == "E" || door.direction == "W")
						{
							text4 = "NS";
						}
						door.ChangeSprite("DoorNoEntry" + text4);
						door.NetworkdoorType = "DoorNoEntry";
					}
					if (this.extraVar == 3)
					{
						door.LockOrDetonatorOrNo();
					}
					if (this.extraVar == 4)
					{
						door.DetonatorOrNo();
					}
					if (this.extraVar == 5)
					{
						door.LockOrDetonator();
					}
					if (this.extraVar == 9)
					{
						door.Lock();
						door.NetworkdoMakeHard = true;
						door.NetworkdoorType = "DoorAutomatic";
						door.openAfterLoad = true;
					}
					else if (this.extraVar == 10)
					{
						door.Lock();
						door.NetworkdoMakeHard = true;
						door.NetworkdoorType = "DoorPanicRoom";
						door.openAfterLoad = true;
					}
					int num11;
					int num12;
					this.tilemapWalls.GetTileAtPosition(new Vector2(base.transform.position.x, base.transform.position.y), out num11, out num12);
					this.tileInfo.tileArray[num11, num12].wallMaterialOffset = 0;
					this.tileInfo.tileArray[num11, num12].wallMaterialOffsetTop = 0;
					this.tileInfo.tileArray[num11, num12].wallMaterial = wallMaterialType.Door;
				}
				if (component.objectName == "Window")
				{
					WindowHelper component6 = component.transform.Find("WindowHelper").GetComponent<WindowHelper>();
					component6.transform.position = zero;
					component6.name = "WindowHelper (" + component.UID + ")";
					component6.NetworkobjectName = "WindowHelper";
					component6.Networkowner = this.ownedByID;
					component6.NetworkstartingChunk = this.startingChunk;
					component6.NetworkstartingPosition = base.transform.position;
					component6.transform.SetParent(component.transform);
					Window window = (Window)component;
					window.windowHelperDir = text2;
					window.windowHelper = component6;
					component6.window = window;
					window.Networkdirection = text2;
					window.NetworkwindowHelperPosition = component6.transform.position;
					int num13;
					int num14;
					this.tilemapWalls.GetTileAtPosition(new Vector2(base.transform.position.x, base.transform.position.y), out num13, out num14);
					if (text2 == "N" || text2 == "S")
					{
						boxCollider2D.size = new Vector2(0.64f, 0.44f);
						boxCollider2D.offset = new Vector2(0f, 0.1f);
						component.transform.GetChild(0).transform.localPosition = new Vector3(0f, 0.12f, -1E-06f);
					}
					else if (text2 == "W" || text2 == "E")
					{
						boxCollider2D.size = new Vector2(0.24f, 0.84f);
						boxCollider2D.offset = new Vector2(0f, -0.02f);
						component.transform.position = new Vector3(component.transform.position.x, component.transform.position.y + 0.28f, component.transform.position.z);
						window.spr.SetSprite(window.spr.GetSpriteIdByName("WindowNS"));
						component.NetworkstartingObjectSprite = "WindowNS";
					}
					this.tileInfo.tileArray[num13, num14].wallMaterialOffset = 0;
					this.tileInfo.tileArray[num13, num14].wallMaterialOffsetTop = 0;
					window.wallMaterial = this.tileInfo.tileArray[num13, num14].wallMaterial;
					this.tileInfo.tileArray[num13, num14].wallMaterial = wallMaterialType.Window;
				}
				if (component.spr != null && component.objectName != "Door" && component.objectName != "Window")
				{
					int num15 = (int)(component.spr.GetBounds().size.y * 100f);
					if (num15 == 79)
					{
						component.tr.position = new Vector3(component.tr.position.x, component.tr.position.y + 0.08f, component.tr.position.z);
						boxCollider2D.offset = new Vector2(boxCollider2D.offset.x, boxCollider2D.offset.y - 0.08f);
					}
				}
				if (component.blocksView)
				{
					component.gameObject.layer = 8;
				}
				if (this.gc.multiplayerMode)
				{
					if (boxCollider2D != null)
					{
						component.NetworkstartingBoxColliderSize = boxCollider2D.size;
						component.NetworkstartingBoxColliderOffset = boxCollider2D.offset;
					}
					if (component.transform.childCount > 0)
					{
						component.NetworkstartingObjectSpritePosition = component.transform.GetChild(0).transform.localPosition;
						if (component.transform.GetChild(0).GetComponent<BoxCollider2D>() != null)
						{
							component.NetworkstartingSpriteBoxColliderSize = component.transform.GetChild(0).GetComponent<BoxCollider2D>().size;
							component.NetworkstartingSpriteBoxColliderOffset = component.transform.GetChild(0).GetComponent<BoxCollider2D>().offset;
						}
					}
					if (this.gc.serverPlayer && !component.simpleObject)
					{
						if (this.gc.levelType != "HomeBase")
						{
							if (this.gc.objectPools)
							{
								NetworkServer.Spawn(gameObject, gameObject.GetComponent<NetworkIdentity>().assetId);
							}
							else
							{
								NetworkServer.Spawn(gameObject);
							}
						}
					}
					else if (!this.gc.clientControlling)
					{
						component.removeClientVersion = true;
						this.gc.objectRealListTemp.Add(component);
					}
				}
			}
		}
		this.spawned = true;
		global::UnityEngine.Object.Destroy(base.gameObject);
	}
}
