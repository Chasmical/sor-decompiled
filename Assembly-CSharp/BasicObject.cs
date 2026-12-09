using System;
using UnityEngine;
using UnityEngine.Networking;

public class BasicObject : MonoBehaviour
{
	private GameController gc;

	private GameResources gr;

	public RandomSelection rnd;

	public GameObject chunkPrefab;

	public LoadLevel loadLevel;

	public TileInfo tileInfo;

	public tk2dTileMap tilemapWalls;

	public void GetInfo()
	{
		this.gc = GameController.gameController;
		this.gr = this.gc.gameResources;
		this.rnd = this.gc.scriptObject.GetComponent<RandomSelection>();
		this.loadLevel = this.gc.scriptObject.GetComponent<LoadLevel>();
		this.tileInfo = this.gc.scriptObject.GetComponent<TileInfo>();
		this.tilemapWalls = this.tileInfo.tilemapWalls;
	}

	public void Spawn(SpawnerBasic spawner, string objectRealName, Vector2 myPos, Vector2 myScale)
	{
		if (!this.gc.serverPlayer && !this.gc.clientControlling)
		{
			spawner.spawned = true;
			return;
		}
		if (this.gc.tileInfo.GetTileData(myPos).tracks)
		{
			spawner.spawned = true;
			return;
		}
		Chunk startingChunkReal = spawner.startingChunkReal;
		if (this.gc.levelTheme == 1 && objectRealName == "Generator" && (startingChunkReal.description == "Hideout" || startingChunkReal.description == "Factory"))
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
			if (this.gc.levelTheme == 2 && (startingChunkReal.description == "Hideout" || startingChunkReal.description == "Factory"))
			{
				objectRealName = "SlimeBarrel";
				flag2 = true;
			}
			else if (this.gc.levelTheme == 3 && (startingChunkReal.description == "Hideout" || startingChunkReal.description == "Factory"))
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
		GameObject gameObject = this.gr.objectPrefabDic[objectRealName];
		if (num < gameObject.GetComponent<ObjectReal>().maxCount)
		{
			Vector3 vector = new Vector3(myPos.x, myPos.y, -0.7f);
			GameObject gameObject2 = null;
			if (this.gc.objectPools)
			{
				gameObject2 = this.gc.poolsScene.SpawnObjectReal(objectRealName, gameObject, vector);
			}
			else
			{
				gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(gameObject, vector, Quaternion.Euler(0f, 0f, 0f));
			}
			ObjectReal component = gameObject2.GetComponent<ObjectReal>();
			gameObject2.name = string.Concat(new object[] { objectRealName, " (", component.UID, ")" });
			component.NetworkobjectName = objectRealName;
			component.scenarioChoice = spawner.scenarioChoice;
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
					Debug.LogError(component + " out of bounds in " + startingChunkReal);
					spawner.spawned = true;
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
				global::UnityEngine.Object.Destroy(gameObject2);
			}
			else if (text == "Yes")
			{
				if (spawner.ownerID != 0 && spawner.ownedByID == 0)
				{
					component.Networkowner = spawner.ownerID;
				}
				else
				{
					component.Networkowner = spawner.ownedByID;
				}
				if (this.gc.levelShape == 2)
				{
					component.Networkowner = 1;
				}
				component.NetworkstartingChunk = spawner.startingChunk;
				component.startingChunkReal = startingChunkReal;
				if (startingChunkReal != null)
				{
					component.hasStartingChunkReal = true;
				}
				component.NetworkstartingChunkRealDescription = startingChunkReal.description;
				component.NetworkstartingSector = startingChunkReal.sector;
				component.chunkFunctionType = startingChunkReal.functionType;
				component.NetworkstartingPosition = myPos;
				component.transform.SetParent(this.gc.objectRealsNest.transform);
				component.extraVar = spawner.extraVar;
				component.important = spawner.important;
				if (!component.movingObject)
				{
					component.gameObject.isStatic = true;
				}
				component.AdjustZ();
				string text2 = "N";
				if (spawner.direction == string.Empty && (component.objectName == "Door" || component.objectName == "Window"))
				{
					Debug.LogError(string.Concat(new object[] { "Direction Missing for ", component, " in ", startingChunkReal }));
				}
				else if (spawner.direction == string.Empty && component.faceAwayFromWalls)
				{
					spawner.skipRotations = true;
					int num5;
					int num6;
					this.tilemapWalls.GetTileAtPosition(new Vector2(myPos.x, myPos.y), out num5, out num6);
					if (this.tileInfo.tileArray[num5, num6 + 1].wallMaterial != wallMaterialType.None)
					{
						spawner.direction = "S";
					}
					else if (this.tileInfo.tileArray[num5, num6 - 1].wallMaterial != wallMaterialType.None)
					{
						spawner.direction = "N";
					}
					else if (this.tileInfo.tileArray[num5 - 1, num6].wallMaterial != wallMaterialType.None)
					{
						spawner.direction = "E";
					}
					else if (this.tileInfo.tileArray[num5 + 1, num6].wallMaterial != wallMaterialType.None)
					{
						spawner.direction = "W";
					}
				}
				else if (spawner.direction == string.Empty && component.faceAwayFromWallsFlipEW)
				{
					spawner.skipRotations = true;
					int num7;
					int num8;
					this.tilemapWalls.GetTileAtPosition(new Vector2(myPos.x, myPos.y), out num7, out num8);
					if (this.tileInfo.tileArray[num7 - 1, num8].wallMaterial != wallMaterialType.None)
					{
						spawner.direction = "E";
					}
					else if (this.tileInfo.tileArray[num7 + 1, num8].wallMaterial != wallMaterialType.None)
					{
						spawner.direction = "W";
						component.transform.localScale = new Vector3(-component.transform.localScale.x, component.transform.localScale.y, component.transform.localScale.z);
					}
					else if (global::UnityEngine.Random.Range(0, 2) == 0)
					{
						spawner.direction = "E";
					}
					else
					{
						spawner.direction = "W";
						component.transform.localScale = new Vector3(-component.transform.localScale.x, component.transform.localScale.y, component.transform.localScale.z);
					}
				}
				else if (spawner.direction == string.Empty)
				{
					spawner.skipRotations = true;
				}
				string direction = spawner.direction;
				if (direction != null)
				{
					if (direction == "N")
					{
						text2 = "N";
						goto IL_0994;
					}
					if (direction == "S")
					{
						text2 = "S";
						goto IL_0994;
					}
					if (direction == "E")
					{
						text2 = "E";
						goto IL_0994;
					}
					if (direction == "W")
					{
						text2 = "W";
						goto IL_0994;
					}
				}
				text2 = "S";
				IL_0994:
				if (startingChunkReal.chunkDirX == "Reverse" && !spawner.skipRotations && text2 != null)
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
				if (startingChunkReal.chunkDirY == "Reverse" && !spawner.skipRotations && text2 != null)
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
				if (startingChunkReal.chunkRotate == 1 && !spawner.skipRotations && text2 != null)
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
				if (spawner.direction != string.Empty && !spawner.skipRotations && !component.fourDirection && text2 == "W")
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
							goto IL_0ECD;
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
							goto IL_0ECD;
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
							goto IL_0ECD;
						}
					}
					if (boxCollider2D != null)
					{
						boxCollider2D.size = new Vector2(0.4f, 0.28f);
						boxCollider2D.offset = new Vector2(0f, 0.06f);
					}
					component2.size = new Vector2(0.56f, 0.56f);
					component2.offset = new Vector2(0f, 0f);
					IL_0ECD:;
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
					this.tilemapWalls.GetTileAtPosition(new Vector2(myPos.x, myPos.y), out num9, out num10);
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
									zero = new Vector3(myPos.x - 0.64f, myPos.y, component.transform.position.z);
									zero2 = new Vector3(myPos.x - 0.14f, myPos.y, component.transform.position.z);
								}
							}
							else
							{
								zero = new Vector3(myPos.x + 0.64f, myPos.y, component.transform.position.z);
								zero2 = new Vector3(myPos.x + 0.14f, myPos.y, component.transform.position.z);
							}
						}
						else
						{
							zero = new Vector3(myPos.x, myPos.y - 0.64f, component.transform.position.z);
							zero2 = new Vector3(myPos.x, myPos.y, component.transform.position.z);
						}
					}
					else
					{
						zero = new Vector3(myPos.x, myPos.y + 0.64f, component.transform.position.z);
						zero2 = new Vector3(myPos.x, myPos.y + 0.26f, component.transform.position.z);
					}
				}
				component.Networkdirection = text2;
				if (component.objectName == "Door")
				{
					DoorHelper component4 = component.transform.Find("DoorHelper").GetComponent<DoorHelper>();
					component4.transform.position = zero;
					component4.name = "DoorHelper (" + component.UID + ")";
					component4.NetworkobjectName = "DoorHelper";
					component4.Networkowner = spawner.ownedByID;
					component4.NetworkstartingChunk = spawner.startingChunk;
					component4.NetworkstartingPosition = myPos;
					component4.transform.SetParent(component.transform);
					DoorHelper2 component5 = component.transform.Find("DoorHelper2").GetComponent<DoorHelper2>();
					component5.transform.position = zero2;
					component5.name = "DoorHelper2 (" + component.UID + ")";
					component5.NetworkobjectName = "DoorHelper2";
					component5.Networkowner = spawner.ownedByID;
					component5.NetworkstartingChunk = spawner.startingChunk;
					component5.NetworkstartingPosition = myPos;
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
					if (spawner.extraVar == 1 && (this.gc.serverPlayer || this.gc.clientControlling))
					{
						door.Lock();
						door.NetworkdoMakeHard = true;
					}
					else if (spawner.extraVar == 7 && (this.gc.serverPlayer || this.gc.clientControlling))
					{
						door.Lock();
						door.NetworkdoMakeHard = true;
					}
					else if (spawner.extraVar == 8 && (this.gc.serverPlayer || this.gc.clientControlling))
					{
						door.Lock();
						door.NetworkdoMakeHard = false;
					}
					if (spawner.extraVar == 2 && (this.gc.serverPlayer || this.gc.clientControlling))
					{
						string text3 = string.Empty;
						if (door.direction == "E" || door.direction == "W")
						{
							text3 = "NS";
						}
						door.ChangeSprite("DoorNoEntry" + text3);
						door.NetworkdoorType = "DoorNoEntry";
					}
					if (spawner.extraVar == 3)
					{
						door.LockOrDetonatorOrNo();
					}
					if (spawner.extraVar == 4)
					{
						door.DetonatorOrNo();
					}
					if (spawner.extraVar == 5)
					{
						door.LockOrDetonator();
					}
					if (spawner.extraVar == 9)
					{
						door.Lock();
						door.NetworkdoMakeHard = true;
						door.NetworkdoorType = "DoorAutomatic";
						door.openAfterLoad = true;
					}
					else if (spawner.extraVar == 10)
					{
						door.Lock();
						door.NetworkdoMakeHard = true;
						door.NetworkdoorType = "DoorPanicRoom";
						door.openAfterLoad = true;
					}
					int num11;
					int num12;
					this.tilemapWalls.GetTileAtPosition(new Vector2(myPos.x, myPos.y), out num11, out num12);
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
					component6.Networkowner = spawner.ownedByID;
					component6.NetworkstartingChunk = spawner.startingChunk;
					component6.NetworkstartingPosition = myPos;
					component6.transform.SetParent(component.transform);
					Window window = (Window)component;
					window.windowHelperDir = text2;
					window.windowHelper = component6;
					component6.window = window;
					window.Networkdirection = text2;
					window.NetworkwindowHelperPosition = component6.transform.position;
					int num13;
					int num14;
					this.tilemapWalls.GetTileAtPosition(new Vector2(myPos.x, myPos.y), out num13, out num14);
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
								NetworkServer.Spawn(gameObject2, gameObject2.GetComponent<NetworkIdentity>().assetId);
							}
							else
							{
								NetworkServer.Spawn(gameObject2);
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
		spawner.spawned = true;
	}
}
