using System;
using System.Collections.Generic;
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

	private bool sortingLayerNameFloors;

	public void GetInfo()
	{
		this.gc = GameController.gameController;
		this.gr = this.gc.gameResources;
		this.rnd = this.gc.scriptObject.GetComponent<RandomSelection>();
		this.loadLevel = this.gc.scriptObject.GetComponent<LoadLevel>();
		this.tileInfo = this.gc.scriptObject.GetComponent<TileInfo>();
		this.tilemapWalls = this.tileInfo.tilemapWalls;
	}

	public void Spawn(SpawnerBasic spawner, string objectRealName, Vector2 myPos, Vector2 myScale, Chunk startingChunkReal)
	{
		bool flag = false;
		if (this.gc.streamingWorld && this.gc.objectVars.objectVarDic[objectRealName].simpleObject)
		{
			flag = true;
		}
		if (!this.gc.serverPlayer && !this.gc.clientControlling && !flag)
		{
			spawner.spawned = true;
			return;
		}
		if (this.gc.tileInfo.GetTileData(myPos).tracks)
		{
			spawner.spawned = true;
			return;
		}
		Vector2 zero = Vector2.zero;
		int num = -99;
		WorldDataObject worldDataObject = null;
		if (this.gc.streamingWorld)
		{
			myPos = new Vector2(myPos.x - 0.64f, myPos.y - 0.64f);
			int num2 = (int)((myPos.x + 0.32f) / 0.64f);
			int num3 = (int)((myPos.y + 0.32f) / 0.64f);
			this.gc.tileInfo.GetTileArray(num2, num3);
			if (this.gc.tileInfo.curStreamingTileArray == null)
			{
				num2--;
				this.gc.tileInfo.GetTileArray(num2, num3);
				if (this.gc.tileInfo.curStreamingTileArray == null)
				{
					num2++;
					num3--;
					this.gc.tileInfo.GetTileArray(num2, num3);
					if (this.gc.tileInfo.curStreamingTileArray == null)
					{
						num2--;
						this.gc.tileInfo.GetTileArray(num2, num3);
						if (this.gc.tileInfo.curStreamingTileArray == null)
						{
							Debug.LogError(string.Concat(new string[]
							{
								"Error spawning BasicObject: ",
								objectRealName,
								" - ",
								num2.ToString(),
								",",
								num3.ToString()
							}));
							return;
						}
					}
				}
			}
			StreamingTileArray curStreamingTileArray = this.gc.tileInfo.curStreamingTileArray;
			this.tilemapWalls = curStreamingTileArray.streamingTileMaps.tilemapWalls;
			TileData[,] tileArray = curStreamingTileArray.tileArray;
			this.gc.tileInfo.curStreamingTileArray = null;
			TileData tileData = this.gc.tileInfo.GetTileData32(myPos);
			zero = new Vector2((float)tileData.posX, (float)tileData.posY);
			worldDataObject = this.gc.saveLoadStreaming.GetChunkWorldDataObject((int)curStreamingTileArray.worldChunkPos.x, (int)curStreamingTileArray.worldChunkPos.y);
			if (worldDataObject != null)
			{
				num = this.gc.saveLoadStreaming.GetObjectElementInWorldDataObject(worldDataObject, (float)tileData.posX, (float)tileData.posY);
			}
			this.tilemapWalls = this.gc.streamingWorldController.curStreamingTilemaps.tilemapWalls;
			this.sortingLayerNameFloors = false;
		}
		else
		{
			this.tilemapWalls = this.gc.tileInfo.tilemapWalls;
		}
		Vector2 vector = myPos;
		if (this.gc.levelTheme == 1 && objectRealName == "Generator" && (startingChunkReal.description == "Hideout" || startingChunkReal.description == "Factory"))
		{
			bool flag2 = true;
			using (List<ObjectReal>.Enumerator enumerator = this.gc.objectRealList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.objectName == "Generator2")
					{
						flag2 = false;
					}
				}
			}
			if (flag2)
			{
				objectRealName = "Generator2";
			}
		}
		bool flag3 = false;
		if (objectRealName == "SwitchBasic")
		{
			if (this.gc.levelTheme == 2 && (startingChunkReal.description == "Hideout" || startingChunkReal.description == "Factory"))
			{
				objectRealName = "SlimeBarrel";
				flag3 = true;
			}
			else if (this.gc.levelTheme == 3 && (startingChunkReal.description == "Hideout" || startingChunkReal.description == "Factory"))
			{
				objectRealName = "ExplodingBarrel";
				flag3 = true;
			}
		}
		int num4 = 0;
		for (int i = 0; i < this.gc.objectRealList.Count; i++)
		{
			if (this.gc.objectRealList[i].objectName == objectRealName)
			{
				num4++;
			}
		}
		GameObject gameObject = this.gr.objectPrefabDic[objectRealName];
		string text = objectRealName;
		if (num4 < gameObject.GetComponent<ObjectReal>().maxCount)
		{
			float num5 = -0.7f;
			if (this.gc.streamingWorld)
			{
				ObjectVar objectVar = this.gc.objectVars.objectVarDic[objectRealName];
				bool shiftTowardWalls = objectVar.shiftTowardWalls;
				bool shiftTowardWallsExclusive = objectVar.shiftTowardWallsExclusive;
				bool faceAwayFromWalls = objectVar.faceAwayFromWalls;
				float num6 = objectVar.shiftAmountN;
				float num7 = objectVar.shiftAmountS;
				float num8 = objectVar.shiftAmountEW;
				if (num6 == 0f)
				{
					num6 = 0.24f;
				}
				if (num7 == 0f)
				{
					num7 = -0.16f;
				}
				if (num8 == 0f)
				{
					num8 = 0.12f;
				}
				bool faceAwayFromWalls2 = objectVar.faceAwayFromWalls;
				string text2 = "N";
				if (!(spawner.direction == "") || (!(objectRealName == "Door") && !(objectRealName == "Window")) || startingChunkReal.userCreated)
				{
					if (spawner.direction == "" && faceAwayFromWalls)
					{
						spawner.skipRotations = true;
						if (this.gc.tileInfo.GetTileData(new Vector2(myPos.x, myPos.y + 0.64f)).wallMaterialOriginal != wallMaterialType.None)
						{
							spawner.direction = "S";
						}
						else if (this.gc.tileInfo.GetTileData(new Vector2(myPos.x, myPos.y - 0.64f)).wallMaterialOriginal != wallMaterialType.None)
						{
							spawner.direction = "N";
						}
						else if (this.gc.tileInfo.GetTileData(new Vector2(myPos.x - 0.64f, myPos.y)).wallMaterialOriginal != wallMaterialType.None)
						{
							spawner.direction = "E";
						}
						else if (this.gc.tileInfo.GetTileData(new Vector2(myPos.x + 0.64f, myPos.y)).wallMaterialOriginal != wallMaterialType.None)
						{
							spawner.direction = "W";
						}
					}
					else if (spawner.direction == "" && faceAwayFromWalls2)
					{
						spawner.skipRotations = true;
						if (this.tileInfo.GetTileData(new Vector2(myPos.x - 0.64f, myPos.y)).wallMaterialOriginal != wallMaterialType.None)
						{
							spawner.direction = "E";
						}
						else if (this.tileInfo.GetTileData(new Vector2(myPos.x + 0.64f, myPos.y)).wallMaterialOriginal != wallMaterialType.None)
						{
							spawner.direction = "W";
						}
						else if (global::UnityEngine.Random.Range(0, 2) == 0)
						{
							spawner.direction = "E";
						}
						else
						{
							spawner.direction = "W";
						}
					}
					else if (spawner.direction == "")
					{
						spawner.skipRotations = true;
					}
				}
				string text3 = spawner.direction;
				if (text3 != null)
				{
					if (text3 == "N")
					{
						text2 = "N";
						goto IL_07BE;
					}
					if (text3 == "S")
					{
						text2 = "S";
						goto IL_07BE;
					}
					if (text3 == "E")
					{
						text2 = "E";
						goto IL_07BE;
					}
					if (text3 == "W")
					{
						text2 = "W";
						goto IL_07BE;
					}
				}
				text2 = "S";
				IL_07BE:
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
				if (shiftTowardWalls)
				{
					try
					{
						try
						{
							if (this.gc.tileInfo.GetTileData(new Vector2(myPos.x, myPos.y + 0.64f)).wallMaterialOriginal != wallMaterialType.None && (text2 == "" || text2 == "S" || spawner.direction == ""))
							{
								myPos = new Vector3(myPos.x, myPos.y + num6, 0f);
							}
						}
						catch
						{
						}
						try
						{
							if (this.gc.tileInfo.GetTileData(new Vector2(myPos.x, myPos.y - 0.64f)).wallMaterialOriginal != wallMaterialType.None && (text2 == "" || text2 == "N" || spawner.direction == ""))
							{
								myPos = new Vector3(myPos.x, myPos.y - num7, 0f);
							}
						}
						catch
						{
						}
						try
						{
							if (this.gc.tileInfo.GetTileData(new Vector2(myPos.x - 0.64f, myPos.y)).wallMaterialOriginal != wallMaterialType.None && (text2 == "" || text2 == "E" || spawner.direction == ""))
							{
								myPos = new Vector3(myPos.x - num8, myPos.y, 0f);
							}
						}
						catch
						{
						}
						try
						{
							if (this.gc.tileInfo.GetTileData(new Vector2(myPos.x + 0.64f, myPos.y)).wallMaterialOriginal != wallMaterialType.None && (text2 == "" || text2 == "W" || spawner.direction == ""))
							{
								myPos = new Vector3(myPos.x + num8, myPos.y, 0f);
							}
						}
						catch
						{
						}
						goto IL_0E74;
					}
					catch
					{
						Debug.LogError("ShiftTowardWalls Error: " + ((this != null) ? this.ToString() : null));
						goto IL_0E74;
					}
				}
				if (shiftTowardWallsExclusive)
				{
					try
					{
						StreamingTilemaps streamingTilemaps = null;
						int num9;
						int num10;
						if (this.gc.streamingWorld)
						{
							num9 = (int)((myPos.x + 0.32f) / 0.64f);
							num10 = (int)((myPos.y + 0.32f) / 0.64f);
							this.gc.tileInfo.GetTileArray(num9, num10);
							streamingTilemaps = this.gc.tileInfo.curStreamingTileArray.streamingTileMaps;
							this.gc.tileInfo.tilemapWalls = streamingTilemaps.tilemapWalls;
						}
						this.gc.tileInfo.tilemapWalls.GetTileAtPosition(new Vector2(myPos.x, myPos.y), out num9, out num10);
						if (this.gc.streamingWorld)
						{
							this.gc.tileInfo.tilemapWalls = streamingTilemaps.tilemapWalls;
							this.gc.tileInfo.tileArray = streamingTilemaps.streamingTileArray.tileArray;
							num9 = this.gc.tileInfo.CorrectTile(num9);
							num10 = this.gc.tileInfo.CorrectTile(num10);
						}
						if (this.gc.tileInfo.GetTileData(new Vector2(myPos.x, myPos.y + 0.64f)).wallMaterialOriginal != wallMaterialType.None && (text2 == "N" || text2 == "S"))
						{
							myPos = new Vector3(myPos.x, myPos.y + num6, 0f);
						}
						else if (this.gc.tileInfo.GetTileData(new Vector2(myPos.x, myPos.y - 0.64f)).wallMaterialOriginal != wallMaterialType.None && (text2 == "N" || text2 == "S"))
						{
							myPos = new Vector3(myPos.x, myPos.y - num7, 0f);
						}
						else if (this.gc.tileInfo.GetTileData(new Vector2(myPos.x - 0.64f, myPos.y)).wallMaterialOriginal != wallMaterialType.None && (text2 == "E" || text2 == "W"))
						{
							myPos = new Vector3(myPos.x - num8, myPos.y, 0f);
						}
						else if (this.gc.tileInfo.GetTileData(new Vector2(myPos.x + 0.64f, myPos.y)).wallMaterialOriginal != wallMaterialType.None && (text2 == "E" || text2 == "W"))
						{
							myPos = new Vector3(myPos.x + num8, myPos.y, 0f);
						}
					}
					catch
					{
						Debug.LogError("ShiftTowardWallsExclusive Error: " + ((this != null) ? this.ToString() : null));
					}
				}
				IL_0E74:
				if (objectRealName == "Door" || objectRealName == "Window")
				{
					if (text2 == "N" || text2 == "S")
					{
						this.gc.tileInfo.GetTileData(new Vector2(myPos.x + 0.64f, myPos.y)).isNearDoor = 2;
						this.gc.tileInfo.GetTileData(new Vector2(myPos.x - 0.64f, myPos.y)).isNearDoor = 1;
					}
					if (objectRealName == "Window" && (text2 == "E" || text2 == "W"))
					{
						this.gc.tileInfo.GetTileData(new Vector2(myPos.x + 0.64f, myPos.y)).isNearWindowS = 1;
					}
					int num11 = (int)((myPos.x + 0.32f) / 0.64f);
					int num12 = (int)((myPos.y + 0.32f) / 0.64f);
					this.gc.tileInfo.GetTileArray(num11, num12);
					StreamingTilemaps streamingTileMaps = this.gc.tileInfo.curStreamingTileArray.streamingTileMaps;
					this.gc.tileInfo.tilemapWalls = streamingTileMaps.tilemapWalls;
					num11 = this.gc.tileInfo.CorrectTile(num11);
					num12 = this.gc.tileInfo.CorrectTile(num12);
					streamingTileMaps.tilemapWalls.SetTile(num11, num12, 0, -1);
					TileData tileData2 = this.gc.tileInfo.GetTileData(myPos);
					tileData2.wallMaterialOffset = 0;
					tileData2.wallMaterialOffsetTop = 0;
					tileData2.wallMaterial = wallMaterialType.None;
					tileData2.wallMaterialOriginal = wallMaterialType.None;
				}
				int num13 = 0;
				int num14 = 0;
				if (startingChunkReal.chunkDirX == "Reverse")
				{
					num13 = 1;
				}
				if (startingChunkReal.chunkDirY == "Reverse")
				{
					num14 = 1;
				}
				Vector2 vector2 = this.gc.objectVars.SetInitialPos(vector, new Vector2(spawner.myPosX, spawner.myPosY), objectRealName, text2, num13, num14, startingChunkReal.chunkRotate);
				myPos = new Vector2(myPos.x + vector2.x, myPos.y + vector2.y);
				text = this.gc.poolsScene.GetObjectPrefabName(objectRealName, myPos, text2, spawner.extraVar, worldDataObject, num);
				gameObject = this.gr.objectPrefabDic[text];
				num5 = this.AdjustZ(myPos, objectVar.onFloor, objectVar.onShadowLayer, objectVar.beneathPlayer);
			}
			Vector3 vector3 = new Vector3(myPos.x, myPos.y, num5);
			GameObject gameObject2 = null;
			if (this.gc.objectPools)
			{
				gameObject2 = this.gc.poolsScene.SpawnObjectReal(text, gameObject, vector3);
			}
			else
			{
				gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(gameObject, vector3, Quaternion.Euler(0f, 0f, 0f));
			}
			ObjectReal component = gameObject2.GetComponent<ObjectReal>();
			gameObject2.name = text + " (" + component.UID.ToString() + ")";
			component.objectName = objectRealName;
			component.scenarioChoice = spawner.scenarioChoice;
			component.wasSwitch = flag3;
			component.originalSpawnerPos = zero;
			component.originalPosReal = vector;
			component.prefabName = text;
			if (this.gc.streamingWorld)
			{
				component.streamingChunkObjectID = this.gc.streamingWorldController.streamingChunkObjectID;
				this.gc.streamingWorldController.objectsInChunkList.Add(component);
			}
			if (this.gc.streamingWorldController.spawningStreamingObjectReal)
			{
				component.spawningStreamingObjectReal = true;
			}
			if (num != -99)
			{
				component.LoadWorldData(worldDataObject, num);
			}
			string text4 = "Yes";
			if (component.dontSpawn)
			{
				text4 = "No";
			}
			if (component.spawnChanceSpecial)
			{
				int num15 = this.gc.FindScenarioDifficulty(component);
				text4 = this.rnd.RandomSelect(component.objectName + "SpawnChance" + num15.ToString(), "Others");
			}
			if ((objectRealName == "Generator" || objectRealName == "Generator2") && num4 >= 4)
			{
				text4 = "No";
			}
			if (objectRealName == "Sign" && startingChunkReal != null && startingChunkReal.userCreated)
			{
				text4 = "Yes";
			}
			if (component.destroyIfBetweenWalls && !startingChunkReal.userCreated)
			{
				int num16 = 0;
				int num17 = 0;
				this.tilemapWalls.GetTileAtPosition(new Vector2(component.transform.position.x, component.transform.position.y), out num16, out num17);
				if (num16 > 157 || num17 > 157)
				{
					ObjectReal objectReal = component;
					Debug.LogError(((objectReal != null) ? objectReal.ToString() : null) + " out of bounds in " + ((startingChunkReal != null) ? startingChunkReal.ToString() : null));
					spawner.spawned = true;
					component.DestroyMe();
					return;
				}
				if (this.gc.tileInfo.DestroyIfBetweenWalls(component.transform.position))
				{
					text4 = "No";
				}
			}
			if (text4 == "No")
			{
				this.gc.playfieldObjectDic.Remove(component.UID);
				this.gc.objectRealList.Remove(component);
				this.gc.objectRealListActive.Remove(component);
				this.gc.objectRealListAnimator.Remove(component);
				this.gc.objectRealListAnimatedSprite.Remove(component);
				this.gc.objectRealListUpdate.Remove(component);
				this.gc.objectRealListWithDestroyed.Remove(component);
				this.gc.quests.RemoveObjectFromQuestLists(component);
				this.gc.quests.bigQuestObjectList.Remove(component);
				component.graphUpdateScene.Apply();
				if (this.gc.objectPools)
				{
					gameObject2.SetActive(false);
				}
				else
				{
					global::UnityEngine.Object.Destroy(gameObject2);
				}
			}
			else if (text4 == "Yes")
			{
				if (spawner.ownerID != 0 && spawner.ownedByID == 0)
				{
					component.owner = spawner.ownerID;
				}
				else
				{
					component.owner = spawner.ownedByID;
				}
				if (this.gc.levelShape == 2)
				{
					component.owner = 1;
				}
				component.startingChunk = spawner.startingChunk;
				component.startingChunkReal = startingChunkReal;
				if (startingChunkReal != null)
				{
					component.hasStartingChunkReal = true;
				}
				component.startingChunkRealDescription = startingChunkReal.description;
				component.startingSector = startingChunkReal.sector;
				component.chunkFunctionType = startingChunkReal.functionType;
				component.startingPosition = myPos;
				component.transform.SetParent(this.gc.objectRealsNest.transform);
				component.extraVar = spawner.extraVar;
				try
				{
					component.extraVarString = spawner.extraVarString;
					component.extraVarString2 = spawner.extraVarString2;
					component.extraVarString3 = spawner.extraVarString3;
					component.extraVarString4 = spawner.extraVarString4;
				}
				catch
				{
				}
				component.important = spawner.important;
				if (!component.movingObject)
				{
					component.gameObject.isStatic = true;
				}
				if (!this.gc.streamingWorld)
				{
					component.AdjustZ();
				}
				else
				{
					component.AdjustZLight();
				}
				string text5 = "N";
				if (spawner.direction == "" && (component.objectName == "Door" || component.objectName == "Window") && !startingChunkReal.userCreated)
				{
					string text6 = "Direction Missing for ";
					ObjectReal objectReal2 = component;
					Debug.LogError(text6 + ((objectReal2 != null) ? objectReal2.ToString() : null) + " in " + ((startingChunkReal != null) ? startingChunkReal.ToString() : null));
				}
				else if (spawner.direction == "" && component.faceAwayFromWalls)
				{
					spawner.skipRotations = true;
					if (this.gc.tileInfo.GetTileData(new Vector2(myPos.x, myPos.y + 0.64f)).wallMaterialOriginal != wallMaterialType.None)
					{
						spawner.direction = "S";
					}
					else if (this.gc.tileInfo.GetTileData(new Vector2(myPos.x, myPos.y - 0.64f)).wallMaterialOriginal != wallMaterialType.None)
					{
						spawner.direction = "N";
					}
					else if (this.gc.tileInfo.GetTileData(new Vector2(myPos.x - 0.64f, myPos.y)).wallMaterialOriginal != wallMaterialType.None)
					{
						spawner.direction = "E";
					}
					else if (this.gc.tileInfo.GetTileData(new Vector2(myPos.x + 0.64f, myPos.y)).wallMaterialOriginal != wallMaterialType.None)
					{
						spawner.direction = "W";
					}
				}
				else if (spawner.direction == "" && component.faceAwayFromWallsFlipEW)
				{
					spawner.skipRotations = true;
					if (this.tileInfo.GetTileData(new Vector2(myPos.x - 0.64f, myPos.y)).wallMaterialOriginal != wallMaterialType.None)
					{
						spawner.direction = "E";
					}
					else if (this.tileInfo.GetTileData(new Vector2(myPos.x + 0.64f, myPos.y)).wallMaterialOriginal != wallMaterialType.None)
					{
						spawner.direction = "W";
						if (this.gc.streamingWorld)
						{
							component.spr.scale = new Vector3(-component.spr.scale.x, component.spr.scale.y, component.spr.scale.z);
						}
						else
						{
							component.transform.localScale = new Vector3(-component.transform.localScale.x, component.transform.localScale.y, component.transform.localScale.z);
						}
					}
					else if (global::UnityEngine.Random.Range(0, 2) == 0)
					{
						spawner.direction = "E";
					}
					else
					{
						spawner.direction = "W";
						if (this.gc.streamingWorld)
						{
							component.spr.scale = new Vector3(-component.spr.scale.x, component.spr.scale.y, component.spr.scale.z);
						}
						else
						{
							component.transform.localScale = new Vector3(-component.transform.localScale.x, component.transform.localScale.y, component.transform.localScale.z);
						}
					}
				}
				else if (spawner.direction == "")
				{
					spawner.skipRotations = true;
				}
				string text3 = spawner.direction;
				if (text3 != null)
				{
					if (text3 == "N")
					{
						text5 = "N";
						goto IL_1A41;
					}
					if (text3 == "S")
					{
						text5 = "S";
						goto IL_1A41;
					}
					if (text3 == "E")
					{
						text5 = "E";
						goto IL_1A41;
					}
					if (text3 == "W")
					{
						text5 = "W";
						goto IL_1A41;
					}
				}
				text5 = "S";
				IL_1A41:
				if (startingChunkReal.chunkDirX == "Reverse" && !spawner.skipRotations && text5 != null)
				{
					if (!(text5 == "N"))
					{
						if (!(text5 == "S"))
						{
							if (!(text5 == "E"))
							{
								if (text5 == "W")
								{
									text5 = "E";
								}
							}
							else
							{
								text5 = "W";
							}
						}
						else
						{
							text5 = "S";
						}
					}
					else
					{
						text5 = "N";
					}
				}
				if (startingChunkReal.chunkDirY == "Reverse" && !spawner.skipRotations && text5 != null)
				{
					if (!(text5 == "N"))
					{
						if (!(text5 == "S"))
						{
							if (!(text5 == "E"))
							{
								if (text5 == "W")
								{
									text5 = "W";
								}
							}
							else
							{
								text5 = "E";
							}
						}
						else
						{
							text5 = "N";
						}
					}
					else
					{
						text5 = "S";
					}
				}
				if (startingChunkReal.chunkRotate == 1 && !spawner.skipRotations && text5 != null)
				{
					if (!(text5 == "N"))
					{
						if (!(text5 == "S"))
						{
							if (!(text5 == "E"))
							{
								if (text5 == "W")
								{
									text5 = "S";
								}
							}
							else
							{
								text5 = "N";
							}
						}
						else
						{
							text5 = "E";
						}
					}
					else
					{
						text5 = "W";
					}
				}
				if (spawner.direction != "" && !spawner.skipRotations && !component.fourDirection && !component.attachedToWall && text5 == "W")
				{
					if (this.gc.streamingWorld)
					{
						component.spr.scale = new Vector3(-component.spr.scale.x, component.spr.scale.y, component.spr.scale.z);
					}
					else
					{
						component.transform.localScale = new Vector3(-component.transform.localScale.x, component.transform.localScale.y, component.transform.localScale.z);
					}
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
					if (!this.gc.streamingWorld)
					{
						BoxCollider2D component2 = component.transform.GetChild(0).GetComponent<BoxCollider2D>();
						text3 = component.colliderSize;
						if (text3 != null)
						{
							if (text3 == "Wide")
							{
								if (boxCollider2D != null)
								{
									boxCollider2D.size = new Vector2(0.64f, 0.24f);
									boxCollider2D.offset = new Vector2(0f, 0.04f);
								}
								component2.size = new Vector2(0.56f, 0.64f);
								component2.offset = new Vector2(0f, 0f);
								goto IL_1F55;
							}
							if (text3 == "Long")
							{
								if (boxCollider2D != null)
								{
									boxCollider2D.size = new Vector2(0.4f, 0.28f);
									boxCollider2D.offset = new Vector2(0f, -0.18f);
								}
								component2.size = new Vector2(0.56f, 1f);
								component2.offset = new Vector2(0f, -0.08f);
								goto IL_1F55;
							}
							if (text3 == "Huge")
							{
								if (boxCollider2D != null)
								{
									boxCollider2D.size = new Vector2(1.04f, 0.68f);
									boxCollider2D.offset = new Vector2(0f, 0.02f);
								}
								component2.size = new Vector2(1.12f, 1.12f);
								component2.offset = new Vector2(0f, 0f);
								Vector3 vector4 = new Vector3(component.transform.position.x, component.transform.position.y, -2f + (component.transform.position.y + 0.4f) * 100f / 100000f);
								component.transform.position = vector4;
								component.transform.GetChild(0).transform.localPosition = new Vector3(0f, 0f, -1E-06f);
								goto IL_1F55;
							}
							if (text3 == "InPrefab")
							{
								goto IL_1F55;
							}
						}
						if (boxCollider2D != null)
						{
							boxCollider2D.size = new Vector2(0.4f, 0.28f);
							boxCollider2D.offset = new Vector2(0f, 0.06f);
						}
						component2.size = new Vector2(0.56f, 0.56f);
						component2.offset = new Vector2(0f, 0f);
					}
					IL_1F55:;
				}
				catch
				{
				}
				if (component.attachedToWall)
				{
					this.gc.tileInfo.GetTileData(component.tr.position);
					this.gc.tileInfo.GetTileData(component.tr.position).isNearAttachedObject = true;
					if (text5 == "W")
					{
						this.gc.tileInfo.GetTileData(new Vector2(component.tr.position.x + 0.64f, component.tr.position.y)).isNearAttachedObject = true;
						this.gc.tileInfo.GetTileData(new Vector2(component.tr.position.x + 1.28f, component.tr.position.y)).isNearAttachedObject = true;
					}
					else if (text5 == "E")
					{
						this.gc.tileInfo.GetTileData(new Vector2(component.tr.position.x - 0.64f, component.tr.position.y)).isNearAttachedObject = true;
						this.gc.tileInfo.GetTileData(new Vector2(component.tr.position.x - 1.28f, component.tr.position.y)).isNearAttachedObject = true;
					}
					else if (text5 == "S")
					{
						this.gc.tileInfo.GetTileData(new Vector2(component.tr.position.x, component.tr.position.y + 0.64f)).isNearAttachedObject = true;
						this.gc.tileInfo.GetTileData(new Vector2(component.tr.position.x, component.tr.position.y + 1.28f)).isNearAttachedObject = true;
					}
					else if (text5 == "N")
					{
						this.gc.tileInfo.GetTileData(new Vector2(component.tr.position.x, component.tr.position.y - 0.64f)).isNearAttachedObject = true;
						this.gc.tileInfo.GetTileData(new Vector2(component.tr.position.x, component.tr.position.y - 1.28f)).isNearAttachedObject = true;
					}
				}
				if (component.shiftTowardWalls)
				{
					component.ShiftTowardWalls();
				}
				else if (component.shiftTowardWallsExclusive)
				{
					component.ShiftTowardWallsExclusive(text5);
				}
				else if (component.objectName != "Door" && component.objectName != "Window" && component.objectName != "DoorHelper" && component.objectName != "DoorHelper2" && component.objectName != "WindowHelper" && component.objectName != "Counter" && component.objectName != "Bars")
				{
					component.shiftAmountS = -0.16f;
					try
					{
						if (this.tileInfo.GetTileData(new Vector2(myPos.x, myPos.y - 0.64f)).wallMaterialOriginal != wallMaterialType.None)
						{
							component.transform.position = new Vector3(component.transform.position.x, component.transform.position.y - component.shiftAmountS, component.transform.position.z);
						}
					}
					catch
					{
					}
				}
				if (component.fourDirection)
				{
					BoxCollider2D component3 = component.transform.GetChild(0).GetComponent<BoxCollider2D>();
					if (text5 == "E")
					{
						component.ChangeSprite(component.objectName + "E");
						component.startingObjectSprite = component.objectName + "E";
						if (!this.gc.streamingWorld)
						{
							if (boxCollider2D != null)
							{
								if (boxCollider2D.size != new Vector2(0.32f, 0.28f))
								{
									boxCollider2D.size = new Vector2(0.32f, 0.28f);
								}
								if (boxCollider2D.offset != new Vector2(-0f, 0.06f))
								{
									boxCollider2D.offset = new Vector2(-0f, 0.06f);
								}
							}
							if (component3.size != new Vector2(0.4f, 0.56f))
							{
								component3.size = new Vector2(0.4f, 0.56f);
							}
							if (component3.offset != new Vector2(0f, 0f))
							{
								component3.offset = new Vector2(0f, 0f);
							}
						}
					}
					else if (text5 == "W")
					{
						component.ChangeSprite(component.objectName + "W");
						component.startingObjectSprite = component.objectName + "W";
						if (!this.gc.streamingWorld)
						{
							if (boxCollider2D != null)
							{
								if (boxCollider2D.size != new Vector2(0.32f, 0.28f))
								{
									boxCollider2D.size = new Vector2(0.32f, 0.28f);
								}
								if (boxCollider2D.offset != new Vector2(0f, 0.06f))
								{
									boxCollider2D.offset = new Vector2(0f, 0.06f);
								}
							}
							if (component3.size != new Vector2(0.4f, 0.56f))
							{
								component3.size = new Vector2(0.4f, 0.56f);
							}
							if (component3.offset != new Vector2(0f, 0f))
							{
								component3.offset = new Vector2(0f, 0f);
							}
						}
					}
					else if (text5 == "N")
					{
						component.ChangeSprite(component.objectName + "N");
						component.startingObjectSprite = component.objectName + "N";
					}
					else if (text5 == "S")
					{
						component.ChangeSprite(component.objectName);
						component.startingObjectSprite = component.objectName;
					}
				}
				Vector3 zero2 = Vector3.zero;
				Vector3 zero3 = Vector3.zero;
				if ((component.objectName == "Door" || component.objectName == "Window") && text5 != null)
				{
					if (!(text5 == "N"))
					{
						if (!(text5 == "S"))
						{
							if (!(text5 == "E"))
							{
								if (text5 == "W")
								{
									zero2 = new Vector3(myPos.x - 0.64f, myPos.y, component.transform.position.z);
									zero3 = new Vector3(myPos.x - 0.14f, myPos.y, component.transform.position.z);
								}
							}
							else
							{
								zero2 = new Vector3(myPos.x + 0.64f, myPos.y, component.transform.position.z);
								zero3 = new Vector3(myPos.x + 0.14f, myPos.y, component.transform.position.z);
							}
						}
						else
						{
							zero2 = new Vector3(myPos.x, myPos.y - 0.64f, component.transform.position.z);
							zero3 = new Vector3(myPos.x, myPos.y + 0f, component.transform.position.z);
						}
					}
					else
					{
						zero2 = new Vector3(myPos.x, myPos.y + 0.64f, component.transform.position.z);
						zero3 = new Vector3(myPos.x, myPos.y + 0.26f, component.transform.position.z);
					}
				}
				component.direction = text5;
				if (component.objectName == "Door")
				{
					((Door)component).SpawnActions(zero2, zero3, spawner.ownedByID, spawner.startingChunk, text5, spawner.extraVar, boxCollider2D, this.tilemapWalls);
				}
				if (component.objectName == "Window")
				{
					((Window)component).SpawnActions(zero2, zero3, spawner.ownedByID, spawner.startingChunk, text5, spawner.extraVar, boxCollider2D, this.tilemapWalls);
				}
				if (component.spr != null)
				{
					if (this.gc.streamingWorld && this.sortingLayerNameFloors)
					{
						component.spr.GetComponent<Renderer>().sortingLayerName = "Floors";
					}
					if (!this.gc.streamingWorld && component.objectName != "Door" && component.objectName != "Window" && (int)(component.spr.GetBounds().size.y * 100f) == 79)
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
						component.startingBoxColliderSize = boxCollider2D.size;
						component.startingBoxColliderOffset = boxCollider2D.offset;
					}
					if (component.transform.childCount > 0)
					{
						component.startingObjectSpritePosition = component.transform.GetChild(0).transform.localPosition;
						if (component.transform.GetChild(0).GetComponent<BoxCollider2D>() != null)
						{
							component.startingSpriteBoxColliderSize = component.transform.GetChild(0).GetComponent<BoxCollider2D>().size;
							component.startingSpriteBoxColliderOffset = component.transform.GetChild(0).GetComponent<BoxCollider2D>().offset;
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
					else if ((this.gc.serverPlayer || !component.simpleObject || !this.gc.streamingWorld) && !this.gc.clientControlling)
					{
						component.removeClientVersion = true;
						this.gc.objectRealListTemp.Add(component);
					}
				}
			}
		}
		spawner.spawned = true;
	}

	public float AdjustZ(Vector2 myPos, bool onFloor, bool onShadowLayer, bool beneathPlayer)
	{
		float num = 0f;
		try
		{
			if (beneathPlayer)
			{
				num = -2f + (myPos.y + 1.28f) * 100f / 100000f;
			}
			else if (!onFloor)
			{
				num = -2f + myPos.y * 100f / 100000f;
			}
			else if (!onShadowLayer)
			{
				this.sortingLayerNameFloors = true;
				num = -0.3f;
			}
			else
			{
				num = -2f + myPos.y * 100f / 100000f;
			}
		}
		catch
		{
		}
		return num;
	}
}
