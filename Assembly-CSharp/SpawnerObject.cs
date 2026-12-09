using System;
using System.Collections.Generic;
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
		int num = 0;
		foreach (KeyValuePair<int, ObjectReal> keyValuePair in this.gc.objectRealDic)
		{
			if (keyValuePair.Value.objectName == objectRealName)
			{
				num++;
			}
		}
		this.objectRealPrefab = Resources.Load<GameObject>(objectRealName);
		if (num < this.objectRealPrefab.GetComponent<ObjectReal>().maxCount)
		{
			Vector3 vector = new Vector3(base.transform.position.x, base.transform.position.y, -0.7f);
			GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.objectRealPrefab, vector, Quaternion.Euler(0f, 0f, 0f));
			ObjectReal component = gameObject.GetComponent<ObjectReal>();
			gameObject.name = string.Concat(new object[] { objectRealName, " (", component.UID, ")" });
			component.NetworkobjectName = objectRealName;
			component.scenarioChoice = this.scenarioChoice;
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
				if (this.gc.tileInfo.tileArray[num3 - 1, num4].wallMaterial != string.Empty && (this.gc.tileInfo.tileArray[num3 + 1, num4].wallMaterial != string.Empty || this.gc.tileInfo.tileArray[num3 + 1, num4 + 1].wallMaterial != string.Empty || this.gc.tileInfo.tileArray[num3 + 1, num4 - 1].wallMaterial != string.Empty))
				{
					text = "No";
				}
				if (this.gc.tileInfo.tileArray[num3 + 1, num4].wallMaterial != string.Empty && (this.gc.tileInfo.tileArray[num3 - 1, num4].wallMaterial != string.Empty || this.gc.tileInfo.tileArray[num3 - 1, num4 + 1].wallMaterial != string.Empty || this.gc.tileInfo.tileArray[num3 - 1, num4 - 1].wallMaterial != string.Empty))
				{
					text = "No";
				}
				if (this.gc.tileInfo.tileArray[num3, num4 + 1].wallMaterial != string.Empty && (this.gc.tileInfo.tileArray[num3, num4 - 1].wallMaterial != string.Empty || this.gc.tileInfo.tileArray[num3 + 1, num4 - 1].wallMaterial != string.Empty || this.gc.tileInfo.tileArray[num3 - 1, num4 - 1].wallMaterial != string.Empty))
				{
					text = "No";
				}
				if (this.gc.tileInfo.tileArray[num3, num4 - 1].wallMaterial != string.Empty && (this.gc.tileInfo.tileArray[num3, num4 + 1].wallMaterial != string.Empty || this.gc.tileInfo.tileArray[num3 + 1, num4 + 1].wallMaterial != string.Empty || this.gc.tileInfo.tileArray[num3 - 1, num4 + 1].wallMaterial != string.Empty))
				{
					text = "No";
				}
				if (this.gc.tileInfo.tileArray[num3, num4 - 1].wallMaterial != string.Empty && this.gc.tileInfo.tileArray[num3, num4 + 1].wallMaterial != string.Empty)
				{
					text = "No";
				}
			}
			if (text == "No")
			{
				this.gc.playfieldObjectDic.Remove(component.UID);
				this.gc.objectRealDic.Remove(component.objectRealID);
				this.gc.objectRealList.Remove(component);
				component.graphUpdateScene.Apply();
				global::UnityEngine.Object.Destroy(gameObject);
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
				component.NetworkstartingChunkRealDescription = chunk.description;
				component.NetworkstartingSector = chunk.sector;
				component.chunkFunctionType = chunk.functionType;
				component.NetworkstartingPosition = base.transform.position;
				component.transform.parent = this.gc.objectRealsNest.transform;
				component.extraVar = this.extraVar;
				component.important = this.important;
				if (!component.movingObject)
				{
					component.gameObject.isStatic = true;
				}
				this.AdjustZ(component);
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
					if (this.tileInfo.tileArray[num5, num6 + 1].wallMaterial != string.Empty)
					{
						this.direction = "S";
					}
					else if (this.tileInfo.tileArray[num5, num6 - 1].wallMaterial != string.Empty)
					{
						this.direction = "N";
					}
					else if (this.tileInfo.tileArray[num5 - 1, num6].wallMaterial != string.Empty)
					{
						this.direction = "E";
					}
					else if (this.tileInfo.tileArray[num5 + 1, num6].wallMaterial != string.Empty)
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
					if (this.tileInfo.tileArray[num7 - 1, num8].wallMaterial != string.Empty)
					{
						this.direction = "E";
					}
					else if (this.tileInfo.tileArray[num7 + 1, num8].wallMaterial != string.Empty)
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
						goto IL_0C6B;
					}
					if (text3 == "S")
					{
						text2 = "S";
						goto IL_0C6B;
					}
					if (text3 == "E")
					{
						text2 = "E";
						goto IL_0C6B;
					}
					if (text3 == "W")
					{
						text2 = "W";
						goto IL_0C6B;
					}
				}
				text2 = "S";
				IL_0C6B:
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
						boxCollider2D = component.transform.FindChild("ObjectColliderChild").GetComponent<BoxCollider2D>();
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
							goto IL_11A4;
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
							goto IL_11A4;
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
							goto IL_11A4;
						}
					}
					if (boxCollider2D != null)
					{
						boxCollider2D.size = new Vector2(0.4f, 0.28f);
						boxCollider2D.offset = new Vector2(0f, 0.06f);
					}
					component2.size = new Vector2(0.56f, 0.56f);
					component2.offset = new Vector2(0f, 0f);
					IL_11A4:;
				}
				catch
				{
				}
				if (component.attachedToWall)
				{
					TileData tileData = this.gc.tileInfo.GetTileData(component.tr.position);
					if (text2 == "W")
					{
						this.gc.tileInfo.tileArray[tileData.posX + 1, tileData.posY].isNearDoorGeneral = true;
					}
					else if (text2 == "E")
					{
						this.gc.tileInfo.tileArray[tileData.posX - 1, tileData.posY].isNearDoorGeneral = true;
					}
					else if (text2 == "S")
					{
						this.gc.tileInfo.tileArray[tileData.posX, tileData.posY + 1].isNearDoorGeneral = true;
					}
					else if (text2 == "N")
					{
						this.gc.tileInfo.tileArray[tileData.posX, tileData.posY - 1].isNearDoorGeneral = true;
					}
				}
				if (component.shiftTowardWalls)
				{
					if (component.shiftAmountN == 99f)
					{
						component.shiftAmountN = 0.24f;
					}
					if (component.shiftAmountS == 99f)
					{
						component.shiftAmountS = -0.16f;
					}
					if (component.shiftAmountEW == 99f)
					{
						component.shiftAmountEW = 0.12f;
					}
					int num9;
					int num10;
					this.tilemapWalls.GetTileAtPosition(new Vector2(base.transform.position.x, base.transform.position.y), out num9, out num10);
					if (this.tileInfo.tileArray[num9, num10 + 1].wallMaterial != string.Empty)
					{
						component.transform.position = new Vector3(component.transform.position.x, component.transform.position.y + component.shiftAmountN, component.transform.position.z);
					}
					if (this.tileInfo.tileArray[num9, num10 - 1].wallMaterial != string.Empty)
					{
						component.transform.position = new Vector3(component.transform.position.x, component.transform.position.y - component.shiftAmountS, component.transform.position.z);
					}
					if (this.tileInfo.tileArray[num9 - 1, num10].wallMaterial != string.Empty)
					{
						component.transform.position = new Vector3(component.transform.position.x - component.shiftAmountEW, component.transform.position.y, component.transform.position.z);
					}
					if (this.tileInfo.tileArray[num9 + 1, num10].wallMaterial != string.Empty)
					{
						component.transform.position = new Vector3(component.transform.position.x + component.shiftAmountEW, component.transform.position.y, component.transform.position.z);
					}
					this.AdjustZ(component);
				}
				else if (component.shiftTowardWallsExclusive)
				{
					if (component.shiftAmountN == 99f)
					{
						component.shiftAmountN = 0.24f;
					}
					if (component.shiftAmountS == 99f)
					{
						component.shiftAmountS = -0.16f;
					}
					if (component.shiftAmountEW == 99f)
					{
						component.shiftAmountEW = 0.12f;
					}
					int num11;
					int num12;
					this.tilemapWalls.GetTileAtPosition(new Vector2(base.transform.position.x, base.transform.position.y), out num11, out num12);
					if (this.tileInfo.tileArray[num11, num12 + 1].wallMaterial != string.Empty && (text2 == "N" || text2 == "S"))
					{
						component.transform.position = new Vector3(component.transform.position.x, component.transform.position.y + component.shiftAmountN, component.transform.position.z);
					}
					else if (this.tileInfo.tileArray[num11, num12 - 1].wallMaterial != string.Empty && (text2 == "N" || text2 == "S"))
					{
						component.transform.position = new Vector3(component.transform.position.x, component.transform.position.y - component.shiftAmountS, component.transform.position.z);
					}
					else if (this.tileInfo.tileArray[num11 - 1, num12].wallMaterial != string.Empty && (text2 == "E" || text2 == "W"))
					{
						component.transform.position = new Vector3(component.transform.position.x - component.shiftAmountEW, component.transform.position.y, component.transform.position.z);
					}
					else if (this.tileInfo.tileArray[num11 + 1, num12].wallMaterial != string.Empty && (text2 == "E" || text2 == "W"))
					{
						component.transform.position = new Vector3(component.transform.position.x + component.shiftAmountEW, component.transform.position.y, component.transform.position.z);
					}
					this.AdjustZ(component);
				}
				else if (component.objectName != "Door" && component.objectName != "Window" && component.objectName != "DoorHelper" && component.objectName != "DoorHelper2" && component.objectName != "WindowHelper" && component.objectName != "Counter" && component.objectName != "Bars")
				{
					component.shiftAmountS = -0.16f;
					int num13;
					int num14;
					this.tilemapWalls.GetTileAtPosition(new Vector2(base.transform.position.x, base.transform.position.y), out num13, out num14);
					if (this.tileInfo.tileArray[num13, num14 - 1].wallMaterial != string.Empty)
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
									zero = new Vector3(base.transform.position.x - 0.64f, base.transform.position.y, component.transform.position.z + 20f);
									zero2 = new Vector3(base.transform.position.x - 0.14f, base.transform.position.y, component.transform.position.z + 20f);
								}
							}
							else
							{
								zero = new Vector3(base.transform.position.x + 0.64f, base.transform.position.y, component.transform.position.z + 20f);
								zero2 = new Vector3(base.transform.position.x + 0.14f, base.transform.position.y, component.transform.position.z + 20f);
							}
						}
						else
						{
							zero = new Vector3(base.transform.position.x, base.transform.position.y - 0.64f, component.transform.position.z + 20f);
							zero2 = new Vector3(base.transform.position.x, base.transform.position.y, component.transform.position.z + 20f);
						}
					}
					else
					{
						zero = new Vector3(base.transform.position.x, base.transform.position.y + 0.64f, component.transform.position.z + 20f);
						zero2 = new Vector3(base.transform.position.x, base.transform.position.y + 0.26f, component.transform.position.z + 20f);
					}
				}
				component.Networkdirection = text2;
				if (component.objectName == "Door")
				{
					DoorHelper component4 = component.transform.FindChild("DoorHelper").GetComponent<DoorHelper>();
					component4.transform.position = zero;
					component4.name = "DoorHelper (" + component.UID + ")";
					component4.NetworkobjectName = "DoorHelper";
					component4.Networkowner = this.ownedByID;
					component4.NetworkstartingChunk = this.startingChunk;
					component4.NetworkstartingPosition = base.transform.position;
					component4.transform.parent = component.transform;
					DoorHelper2 component5 = component.transform.FindChild("DoorHelper2").GetComponent<DoorHelper2>();
					component5.transform.position = zero2;
					component5.name = "DoorHelper2 (" + component.UID + ")";
					component5.NetworkobjectName = "DoorHelper2";
					component5.Networkowner = this.ownedByID;
					component5.NetworkstartingChunk = this.startingChunk;
					component5.NetworkstartingPosition = base.transform.position;
					component5.transform.parent = component.transform;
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
					int num15;
					int num16;
					this.tilemapWalls.GetTileAtPosition(new Vector2(base.transform.position.x, base.transform.position.y), out num15, out num16);
					this.tileInfo.tileArray[num15, num16].wallMaterialOffset = 0;
					this.tileInfo.tileArray[num15, num16].wallMaterialOffsetTop = 0;
					this.tileInfo.tileArray[num15, num16].wallMaterial = "Door";
				}
				if (component.objectName == "Window")
				{
					WindowHelper component6 = component.transform.FindChild("WindowHelper").GetComponent<WindowHelper>();
					component6.transform.position = zero;
					component6.name = "WindowHelper (" + component.UID + ")";
					component6.NetworkobjectName = "WindowHelper";
					component6.Networkowner = this.ownedByID;
					component6.NetworkstartingChunk = this.startingChunk;
					component6.NetworkstartingPosition = base.transform.position;
					component6.transform.parent = component.transform;
					Window window = (Window)component;
					window.windowHelperDir = text2;
					window.windowHelper = component6;
					component6.window = window;
					window.Networkdirection = text2;
					window.NetworkwindowHelperPosition = component6.transform.position;
					int num17;
					int num18;
					this.tilemapWalls.GetTileAtPosition(new Vector2(base.transform.position.x, base.transform.position.y), out num17, out num18);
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
					this.tileInfo.tileArray[num17, num18].wallMaterialOffset = 0;
					this.tileInfo.tileArray[num17, num18].wallMaterialOffsetTop = 0;
					window.wallMaterial = this.tileInfo.tileArray[num17, num18].wallMaterial;
					this.tileInfo.tileArray[num17, num18].wallMaterial = "Window";
				}
				if (component.spr != null && component.objectName != "Door" && component.objectName != "Window")
				{
					int num19 = (int)(component.spr.GetBounds().size.y * 100f);
					if (num19 == 79)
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
					if (this.gc.serverPlayer)
					{
						if (this.gc.levelType != "HomeBase")
						{
							NetworkServer.Spawn(gameObject);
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

	public void AdjustZ(ObjectReal objectReal)
	{
		try
		{
			if (!objectReal.OnFloor)
			{
				Vector3 vector = new Vector3(objectReal.transform.position.x, objectReal.transform.position.y, -2f + objectReal.transform.position.y * 100f / 100000f);
				objectReal.transform.position = vector;
				objectReal.transform.GetChild(0).transform.localPosition = new Vector3(0f, 0f, -1E-06f);
			}
			else
			{
				objectReal.spr.GetComponent<Renderer>().sortingLayerName = "Floors";
				Vector3 vector = new Vector3(objectReal.transform.position.x, objectReal.transform.position.y, -0.3f);
				objectReal.transform.position = vector;
				objectReal.transform.GetChild(0).transform.localPosition = new Vector3(0f, 0f, -1E-06f);
			}
		}
		catch
		{
		}
	}

	private void Update()
	{
	}
}
